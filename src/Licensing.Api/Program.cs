using System.Reflection;

using Licensing.Api.DependencyInjection;
using Licensing.Api.Services;
using Licensing.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using WorkTrack.Events.DependencyInjection;
using WorkTrack.Localization.DependencyInjection;
using WorkTrack.Metrics.DependencyInjection;
using WorkTrack.Monitoring.DependencyInjection;
using WorkTrack.Security.DependencyInjection;
using WorkTrack.ServiceFoundation.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Загружаем дополнительные файлы конфигурации
// Порядок важен: более поздние файлы переопределяют более ранние
builder.Configuration
    .AddJsonFile("appsettings.Serilog.json", optional: true, reloadOnChange: true)
    .AddJsonFile("appsettings.WorkTrack.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.Serilog.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.WorkTrack.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

// Настройка Serilog из конфигурации
// UseSerilog() автоматически регистрирует Serilog в DI контейнере
// Конфигурация загружается из appsettings.json и appsettings.Serilog.json
builder.Host.UseSerilogFromConfiguration(builder.Configuration);

// Configure WorkTrack.ServiceFoundation
// Автоматически найдет и зарегистрирует все IServiceInstaller из указанных сборок
// Все настройки загружаются из конфигурации автоматически

// Вариант 1: Базовое использование (рекомендуется)
builder.Services.AddWorkTrackFoundation(
    builder.Configuration,
    foundation =>
    {
        // Указываем сборки для поиска Installer'ов и обработчиков MediatR
        foundation.CommandHandlerAssemblies =
        [
            Assembly.GetExecutingAssembly(), // Для поиска Installer'ов из API
            typeof(ApplicationDbContext).Assembly, // Для поиска Installer'ов из Infrastructure
            typeof(Licensing.Application.Installers.ApplicationServiceInstaller).Assembly, // Для поиска Handlers из Application
        ];

        // Все остальные настройки (Licensing, HealthChecks, DomainEvents, Swagger)
        // загружаются автоматически из конфигурации через ConfigureFromConfiguration()
    });

// Вариант 2: Использование Builder паттерна (для сложных сценариев)
// builder.Services.AddWorkTrackFoundation(
//     builder.Configuration,
//     builder => builder
//         .WithLicensing("Licensing")
//         .WithDetailedHealthChecks(true)
//         .WithSwaggerEnabled(true)
//         .WithApiName("Licensing API")
//         .WithApiVersion("v1")
//         .WithApiDescription("API для Licensing")
//         .WithDomainEventsEnabled(true)
//         .WithCommandHandlerAssemblies(
//             Assembly.GetExecutingAssembly(),
//             typeof(ApplicationDbContext).Assembly,
//             typeof(Licensing.Application.Commands.CreateProductCommand).Assembly
//         )
// Configure WorkTrack.Metrics
// Автоматически настраивает метрики из конфигурации
builder.Services.AddWorkTrackMetrics(builder.Configuration);

// Configure WorkTrack.Monitoring
// Автоматически настраивает мониторинг (OpenTelemetry, Prometheus, Log Enrichment) из конфигурации
// Регистрация выполняется через MonitoringServiceInstaller
// Не нужно вызывать здесь, так как MonitoringServiceInstaller автоматически регистрируется через AddWorkTrackFoundation

// Configure WorkTrack.Security
// Автоматически настраивает безопасность из конфигурации
builder.Services.AddWorkTrackSecurity(builder.Configuration);

// Configure WorkTrack.Localization
// Автоматически настраивает локализацию из конфигурации
builder.Services.AddWorkTrackLocalization(builder.Configuration);

// Configure WorkTrack.Communication
// Автоматически настраивает клиенты для межсервисного взаимодействия из конфигурации
builder.Services.AddWorkTrackCommunication(builder.Configuration);

// Configure DotNetCore.CAP для интеграционных событий
// Настраиваем CAP с Kafka и PostgreSQL на основе конфигурации
// ВАЖНО: AddCap должен быть вызван ДО AddWorkTrackEvents, так как AddWorkTrackEvents использует ICapPublisher
string eventsBroker = builder.Configuration["WorkTrack:Events:Broker"] ?? "Kafka";
string eventsStorage = builder.Configuration["WorkTrack:Events:Storage"] ?? "PostgreSql";
string kafkaServers = builder.Configuration["WorkTrack:Events:Kafka:BootstrapServers"]
    ?? builder.Configuration["WorkTrack:Events:BrokerSettings:Kafka:Servers"]
    ?? "kafka:29092";
string postgresConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection string is required for CAP");

builder.Services.AddCap(options =>
{
    // Настройка PostgreSQL storage
    if (eventsStorage.Equals("PostgreSql", StringComparison.OrdinalIgnoreCase))
    {
        options.UsePostgreSql(postgresOptions =>
        {
            postgresOptions.ConnectionString = postgresConnection;
            postgresOptions.Schema = "public";
        });
    }

    // Настройка Kafka transport
    if (eventsBroker.Equals("Kafka", StringComparison.OrdinalIgnoreCase))
    {
        options.UseKafka(kafkaOptions =>
        {
            kafkaOptions.Servers = kafkaServers;
            kafkaOptions.MainConfig.Add("allow.auto.create.topics", "true");

            // Настройки для consumer (если указан GroupId)
            string? groupId = builder.Configuration["WorkTrack:Events:Kafka:GroupId"];
            if (!string.IsNullOrWhiteSpace(groupId))
            {
                // ВАЖНО: group.id нужен для consumer
                // CAP использует DefaultGroupName для consumer, если он указан
                options.DefaultGroupName = groupId;
            }
        });
    }

    // Опции CAP
    string maxRetriesStr = builder.Configuration["WorkTrack:Events:RetryPolicy:MaxRetries"] ?? "5";
    options.FailedRetryCount = int.Parse(maxRetriesStr, System.Globalization.CultureInfo.InvariantCulture);
    options.SucceedMessageExpiredAfter = 24 * 3600;
});

// Configure WorkTrack.Events
// Автоматически настраивает систему интеграционных событий из конфигурации
builder.Services.AddWorkTrackEvents(
    builder.Configuration,
    events =>
    {
        // Автоматическая регистрация обработчиков событий из указанных сборок
        events.HandlerAssemblies =
        [
            typeof(Licensing.Application.IntegrationEventHandlers.TenantCreatedIntegrationEventHandler).Assembly
        ];

        // Все остальные настройки (Broker, Storage, RetryPolicy) загружаются
        // автоматически из конфигурации через ConfigureFromConfiguration()
        // См. appsettings.json -> WorkTrack:Events
    });

// Configure gRPC
builder.Services.AddGrpc(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
});

WebApplication app = builder.Build();

// Автоматическое применение миграций при старте приложения
// ВАЖНО: Это должно быть ДО использования app, но ПОСЛЕ Build()
using (IServiceScope scope = app.Services.CreateScope())
{
    IServiceProvider services = scope.ServiceProvider;
    try
    {
        ApplicationDbContext context = services.GetRequiredService<ApplicationDbContext>();
        ILogger<Program> logger = services.GetRequiredService<ILogger<Program>>();

        // Проверяем, есть ли ожидающие миграции
        IEnumerable<string> pendingMigrations = await context.Database.GetPendingMigrationsAsync();
        IEnumerable<string> migrations = pendingMigrations as string[] ?? pendingMigrations.ToArray();

        logger.LogInformation(
            "Checking for pending migrations. Found {Count} pending migrations: {Migrations}",
            migrations.Count(),
            string.Join(", ", migrations));

        if (migrations.Any())
        {
            logger.LogInformation(
                "Applying {Count} pending migrations: {Migrations}",
                migrations.Count(),
                string.Join(", ", migrations));

            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully");
        }
        else
        {
            logger.LogInformation("No pending migrations to apply");
        }
    }
#pragma warning disable CA1031
    catch (Exception ex)
#pragma warning restore CA1031
    {
        ILogger<Program> logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while applying database migrations");

        // Не прерываем запуск приложения, если миграции не применились
        // В production это должно быть более строгим
    }
}

// Development-специфичные настройки (должны быть ДО UseWorkTrackFoundation)
if (app.Environment.IsDevelopment())
{
    // Детальная страница ошибок для разработки
    // Показывает полный stack trace и детали исключений
    // Должен быть первым в pipeline для перехвата исключений
    app.UseDeveloperExceptionPage();
}

// WorkTrack Foundation middleware (Exception Handling, Swagger, Health Checks)
app.UseWorkTrackFoundation();

// WorkTrack Metrics middleware (HTTP metrics collection)
// Должен быть после UseWorkTrackFoundation, но до UseHttpsRedirection
app.UseWorkTrackMetrics();

// WorkTrack Monitoring middleware (Prometheus, OpenTelemetry)
// Должен быть после UseWorkTrackMetrics
app.UseWorkTrackMonitoring();

if (app.Environment.IsDevelopment())
{
    // Дополнительные настройки Swagger UI для удобства разработки
    // Эти настройки расширяют базовую конфигурацию из UseWorkTrackFoundation
    app.UseSwaggerUI(cfg =>
    {
        cfg.DisplayRequestDuration(); // Показывать время выполнения запроса
        cfg.EnableTryItOutByDefault(); // Автоматически включать "Try it out"
        cfg.EnablePersistAuthorization(); // Сохранять авторизацию между перезагрузками
        cfg.EnableDeepLinking(); // Прямые ссылки на операции
        cfg.EnableFilter(); // Включить фильтр поиска
        cfg.ShowExtensions(); // Показывать расширения
        cfg.ShowCommonExtensions(); // Показывать общие расширения
        cfg.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List); // Раскрывать операции по умолчанию
    });
}

app.UseHttpsRedirection();

// WorkTrack Localization middleware (автоматическое определение культуры)
// Должен быть после UseHttpsRedirection, но до UseAuthentication
app.UseWorkTrackLocalization();

// CORS должен быть после UseHttpsRedirection, но до UseAuthentication
if (app.Environment.IsDevelopment())
{
    // CORS для разработки (разрешить все источники для удобства тестирования)
    // Регистрация CORS выполняется в ApiServiceInstaller
    app.UseCors();
}

app.UseAuthentication();
app.UseWorkTrackSecurity();
app.UseAuthorization();

// FastEndpoints вместо MapControllers
app.UseFastEndpoints();

// DotNetCore.CAP не требует вызова UseCap() в middleware pipeline
// CAP автоматически регистрирует необходимые сервисы и обработчики через AddCap()
// Публикация событий выполняется через ICapPublisher, подписка - через [CapSubscribe]

// Регистрация gRPC сервисов
app.MapGrpcService<LicensingGrpcService>();

await app.RunAsync();

/// <summary>
/// Явное объявление Program для WebApplicationFactory в тестах.
/// В .NET 6+ с top-level statements Program - неявный класс,
/// поэтому WebApplicationFactory не может его найти без этого объявления.
/// </summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1515:Make class internal", Justification = "Required to be public for WebApplicationFactory in tests")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "S1118:Utility classes should not have public constructors", Justification = "Required empty class for WebApplicationFactory")]
internal partial class Program
{
}
