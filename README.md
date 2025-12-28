# Licensing Service

Микросервис для управления тарифными планами, лицензиями и проверки доступа к функциям в экосистеме WorkTrack Platform.

## Описание

Licensing Service отвечает за:
- Управление тарифными планами (Plans) и их функциями (Features)
- Управление лицензиями арендаторов (Tenant Licenses)
- Проверку доступа к функциям на основе текущей лицензии
- Автоматическое создание trial лицензий для новых арендаторов
- Фоновую проверку истечения лицензий

## Архитектура

Сервис построен на основе Clean Architecture и DDD принципов:

```
src/
├── Licensing.Api/              # API слой (FastEndpoints, gRPC)
├── Licensing.Application/      # Слой приложения (Use Cases, Commands, Queries)
├── Licensing.Domain/           # Доменный слой (Entities, Value Objects, Domain Events)
├── Licensing.Infrastructure/  # Инфраструктурный слой (EF Core, Repositories)
└── Licensing.Contracts/       # Контракты (Integration Events, gRPC proto)
```

## Основные компоненты

### Доменная модель

- **Plan** - тарифный план с набором функций
- **Feature** - функция плана с лимитами использования
- **TenantLicense** - лицензия арендатора с State Pattern для управления статусами

### Use Cases

- **Plans**: CreatePlan, UpdatePlan, DeletePlan, GetPlan, ListPlans
- **Licenses**: StartTrial, AssignPlan, SuspendLicense, ResumeLicense, GetLicense
- **Feature Access**: CheckFeatureAccess (через gRPC)

### API Endpoints

#### Plans
- `POST /api/v1/plans` - создание плана
- `GET /api/v1/plans` - список планов (с пагинацией)
- `GET /api/v1/plans/{planId}` - получение плана по ID
- `PUT /api/v1/plans/{planId}` - обновление плана
- `DELETE /api/v1/plans/{planId}` - удаление плана

#### Licenses
- `POST /api/v1/tenants/{tenantId}/trial/start` - запуск trial периода
- `POST /api/v1/tenants/{tenantId}/license` - назначение плана
- `GET /api/v1/tenants/{tenantId}/license` - получение лицензии
- `POST /api/v1/tenants/{tenantId}/license/suspend` - приостановка лицензии
- `POST /api/v1/tenants/{tenantId}/license/resume` - возобновление лицензии

### gRPC Service

- `CheckFeatureAccess` - проверка доступа к одной фиче
- `CheckAllFeaturesAccess` - проверка доступа ко всем фичам
- `GetLicenseInfo` - получение информации о лицензии

## Запуск

### Локально (Docker Compose)

```bash
cd docker
docker-compose up -d
```

Сервис будет доступен по адресу: `http://localhost:5002`

### Локально (без Docker)

```bash
cd src/Licensing.Api
dotnet run
```

## Конфигурация

Основные настройки находятся в `appsettings.json` и `appsettings.WorkTrack.json`:

- **Database**: PostgreSQL (строка подключения в `ConnectionStrings:DefaultConnection`)
- **Cache**: Redis (строка подключения в `ConnectionStrings:Redis`)
- **Events**: Kafka + PostgreSQL (настройки в `WorkTrack:Events`)
- **Monitoring**: Prometheus, OpenTelemetry (настройки в `WorkTrack:Monitoring`)

## Интеграция

### События (Kafka)

Сервис публикует события:
- `license.created.v1` - лицензия создана
- `license.activated.v1` - лицензия активирована
- `license.suspended.v1` - лицензия приостановлена
- `license.expired.v1` - лицензия истекла

Сервис подписывается на события:
- `identity.tenant.created.v1` - автоматически создает trial лицензию

### gRPC

Другие сервисы могут вызывать gRPC методы для проверки доступа к функциям:

```csharp
var client = new LicensingFacade.LicensingFacadeClient(channel);
var response = await client.CheckFeatureAccessAsync(
    new CheckFeatureAccessRequest
    {
        TenantId = tenantId.ToString(),
        FeatureKey = "advanced-reporting"
    });
```

## Тестирование

```bash
# Unit тесты
dotnet test tests/Licensing.UnitTests

# Integration тесты
dotnet test tests/Licensing.IntegrationTests

# Functional тесты
dotnet test tests/Licensing.FunctionalTests
```

## Документация API

После запуска сервиса документация доступна по адресу:
- Swagger UI: `http://localhost:5002/swagger`

## Разработка

### Создание миграции

```bash
cd src/Licensing.Api
dotnet ef migrations add MigrationName --project ../Licensing.Infrastructure
```

Миграции применяются автоматически при старте приложения.

### Добавление новой функции

1. Создать Feature в Plan через API или seed данные
2. Использовать `CheckFeatureAccess` для проверки доступа
3. Обработать результат в бизнес-логике

## Лицензия

MIT
