# 🔔 Интеграционные события в шаблоне

Шаблон включает интеграцию с **WorkTrack.Events** для публикации и обработки интеграционных событий между микросервисами.

## 📦 Установка

Пакет `WorkTrack.Events` уже добавлен в шаблон. При создании нового микросервиса из шаблона он будет автоматически включен.

## ⚙️ Конфигурация

Настройки событий находятся в `appsettings.json`:

```json
{
  "WorkTrack": {
    "Events": {
      "Broker": "Kafka",
      "Storage": "PostgreSql",
      "EnableDashboard": true,
      "RetryPolicy": {
        "MaxRetries": 5,
        "BackoffMultiplier": 2.0
      }
    }
  }
}
```

## 🚀 Использование

### 1. Объявление события

События объявляются в слое `Contracts` и наследуются от `BaseIntegrationEvent`:

```csharp
using WorkTrack.Events;
using WorkTrack.Events.Attributes;

[IntegrationEvent("product.created.v1", "Продукт создан")]
public sealed record ProductCreatedIntegrationEvent : BaseIntegrationEvent
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; }
    public DateTime CreatedAt { get; init; }
}
```

### 2. Публикация события

События публикуются в обработчиках команд через `IIntegrationEventPublisher`:

```csharp
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IIntegrationEventPublisher eventPublisher;
    
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Доменная логика
        var product = new Product(...);
        await productRepository.AddAsync(product, cancellationToken);
        
        // Публикация события в рамках транзакции (Outbox паттерн)
        var integrationEvent = new ProductCreatedIntegrationEvent(...);
        await eventPublisher.PublishAsync(integrationEvent, cancellationToken);
        
        // Сохранение (событие отправляется атомарно)
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
```

### 3. Обработка события

Обработчики событий создаются в слое `Application`:

```csharp
using DotNetCore.CAP;
using WorkTrack.Events;
using WorkTrack.Events.Attributes;

[IntegrationEventHandler("product.created.v1", "Обработка создания продукта")]
public sealed class ProductCreatedEventHandler 
    : IIntegrationEventHandler<ProductCreatedIntegrationEvent>, ICapSubscribe
{
    [CapSubscribe("product.created.v1")]
    public Task HandleAsync(ProductCreatedIntegrationEvent @event, CancellationToken cancellationToken)
    {
        // Обработка события
        // CAP гарантирует доставку "хотя бы раз"
        return Task.CompletedTask;
    }
}
```

## 📋 Примеры в шаблоне

- **Событие**: `Licensing.Contracts/Events/ProductCreatedIntegrationEvent.cs`
- **Публикация**: `Licensing.Application/Handlers/CreateProductCommandHandler.cs`
- **Обработка**: `Licensing.Application/Handlers/ProductCreatedEventHandler.cs`

## 🔧 Регистрация

Регистрация выполняется автоматически в `Program.cs`:

```csharp
builder.Services.AddWorkTrackEvents(
    builder.Configuration,
    events =>
    {
        events.HandlerAssemblies = new[]
        {
            typeof(ProductCreatedEventHandler).Assembly
        };
    });
```

Обработчики с атрибутом `[IntegrationEventHandler]` регистрируются автоматически.

## 📚 Дополнительная информация

См. документацию пакета: https://github.com/WorkTrack-Team/WorkTrack.Events
