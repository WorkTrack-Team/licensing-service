# WorkTrack.Communication - Примеры использования

Этот документ содержит примеры использования `WorkTrack.Communication` для межсервисного взаимодействия в микросервисах WorkTrack Platform.

## Содержание

1. [Быстрый старт](#быстрый-старт)
2. [HTTP клиенты](#http-клиенты)
3. [gRPC клиенты](#grpc-клиенты)
4. [Конфигурация](#конфигурация)
5. [Примеры использования](#примеры-использования)

## Быстрый старт

### 1. Регистрация в Program.cs

```csharp
// WorkTrack.Communication уже зарегистрирован в Program.cs
builder.Services.AddWorkTrackCommunication(builder.Configuration);
```

### 2. Регистрация HTTP клиента

В `ApplicationServiceInstaller.cs`:

```csharp
// Регистрация HTTP клиента для внешнего сервиса
services.AddWorkTrackHttpClient<MyServiceClient>("Licensing");
```

### 3. Использование в сервисе

```csharp
public class MyService(IWorkTrackHttpClient httpClient)
{
    public async Task<string> GetDataAsync(CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/data");
        HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        
        return string.Empty;
    }
}
```

## HTTP клиенты

### Базовое использование

```csharp
public class ExternalWeatherService(IWorkTrackHttpClient httpClient)
{
    public async Task<string?> GetWeatherDataAsync(string location, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get, 
            $"https://api.weather.example.com/forecast?location={location}");
        
        HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        
        return null;
    }
}
```

### POST запрос с JSON телом

```csharp
public async Task<bool> SendDataAsync(object data, CancellationToken cancellationToken)
{
    HttpResponseMessage response = await httpClient.SendAsync(
        () => new HttpRequestMessage(HttpMethod.Post, "https://api.example.com/data")
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(data),
                System.Text.Encoding.UTF8,
                "application/json")
        },
        cancellationToken);
    
    return response.IsSuccessStatusCode;
}
```

### Запрос с заголовками

```csharp
public async Task<string> GetDataWithAuthAsync(string token, CancellationToken cancellationToken)
{
    var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/data");
    request.Headers.Add("Authorization", $"Bearer {token}");
    request.Headers.Add("X-Custom-Header", "value");
    
    HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
    return await response.Content.ReadAsStringAsync(cancellationToken);
}
```

## gRPC клиенты

### Регистрация gRPC клиента

```csharp
// В ApplicationServiceInstaller.cs
services.AddWorkTrackGrpcClient<MyGrpcServiceClient>("GrpcLicensing");
```

### Использование gRPC клиента

```csharp
public class WeatherGrpcService(IWorkTrackGrpcClient grpcClient)
{
    public async Task<WeatherResponse> GetWeatherAsync(string location, CancellationToken cancellationToken)
    {
        var request = new GetWeatherRequest { Location = location };
        
        var response = await grpcClient.CallAsync(
            (req, options) => weatherServiceClient.GetWeatherAsync(req, options),
            request,
            cancellationToken);
        
        return response;
    }
}
```

## Конфигурация

### appsettings.json

```json
{
  "WorkTrack": {
    "Communication": {
      "ServiceDiscovery": {
        "Type": "Static",
        "Services": {
          "WeatherService": "https://api.weather.example.com",
          "UserService": "https://api.users.example.com"
        }
      },
      "RetryPolicy": {
        "MaxRetries": 3,
        "BackoffType": "Exponential",
        "InitialDelay": "00:00:01",
        "MaxDelay": "00:00:10"
      },
      "CircuitBreaker": {
        "FailureThreshold": 5,
        "SamplingDuration": "00:01:00",
        "MinimumThroughput": 2,
        "DurationOfBreak": "00:00:30"
      }
    }
  }
}
```

### Service Discovery типы

- **Static** - статическая конфигурация сервисов
- **Consul** - использование Consul для Service Discovery
- **Kubernetes** - использование Kubernetes DNS

## Примеры использования

### Пример 1: Получение данных из внешнего API

```csharp
public class ExternalWeatherService(IWorkTrackHttpClient httpClient)
{
    public async Task<WeatherData?> GetWeatherAsync(string location, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get, 
            $"https://api.weather.example.com/forecast?location={location}");
        
        HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        
        if (response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync(cancellationToken);
            return System.Text.Json.JsonSerializer.Deserialize<WeatherData>(json);
        }
        
        return null;
    }
}
```

### Пример 2: Отправка данных во внешний сервис

```csharp
public async Task<bool> SendWeatherDataAsync(WeatherData data, CancellationToken cancellationToken)
{
    HttpResponseMessage response = await httpClient.SendAsync(
        () => new HttpRequestMessage(HttpMethod.Post, "https://api.weather.example.com/data")
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(data),
                System.Text.Encoding.UTF8,
                "application/json")
        },
        cancellationToken);
    
    return response.IsSuccessStatusCode;
}
```

### Пример 3: Использование в Command Handler

```csharp
public sealed class CreateWeatherForecastCommandHandler(
    IWeatherForecastRepository repository,
    ExternalWeatherService externalService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWeatherForecastCommand, WeatherForecastDto>
{
    public async Task<WeatherForecastDto> Handle(
        CreateWeatherForecastCommand request, 
        CancellationToken cancellationToken)
    {
        // Получаем дополнительные данные из внешнего сервиса
        string? externalData = await externalService.GetWeatherDataAsync(
            request.Location, 
            cancellationToken);
        
        // Создаем сущность с учетом внешних данных
        var weatherForecast = new WeatherForecast(...);
        
        await repository.AddAsync(weatherForecast, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return new WeatherForecastDto(...);
    }
}
```

### Пример 4: Обработка ошибок

```csharp
public async Task<string?> GetDataWithErrorHandlingAsync(CancellationToken cancellationToken)
{
    try
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/data");
        HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            // Обрабатываем HTTP ошибки
            string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            // Логируем ошибку
            return null;
        }
        
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
    catch (HttpRequestException ex)
    {
        // Обрабатываем сетевые ошибки
        // WorkTrack.Communication автоматически применяет Retry и Circuit Breaker
        // но некоторые ошибки все равно могут возникнуть
        // Логируем исключение
        return null;
    }
}
```

## Преимущества WorkTrack.Communication

✅ **Автоматические повторы** - Retry Policy с экспоненциальным или линейным backoff  
✅ **Circuit Breaker** - защита от каскадных сбоев  
✅ **Service Discovery** - поддержка Static, Consul и Kubernetes  
✅ **Типобезопасность** - использование SmartEnum для опций  
✅ **Производительность** - использование ValueTask для синхронных операций  
✅ **Fluent API** - удобный builder для создания HTTP запросов  

## Дополнительные ресурсы

- [WorkTrack.Communication README](../../../WorkTrack.Communication/README.md)
- [Примеры кода](../Examples/CommunicationExamples.cs)
- [Сервисы с примерами](../Services/)
