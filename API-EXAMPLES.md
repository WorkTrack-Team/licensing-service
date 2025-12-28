# Licensing Service - Примеры использования API

## Создание тарифного плана

```bash
curl -X POST http://localhost:5002/api/v1/plans \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Professional Plan",
    "description": "Профессиональный план для малого бизнеса",
    "isActive": true
  }'
```

**Ответ:**
```json
{
  "planId": "550e8400-e29b-41d4-a716-446655440000",
  "name": "Professional Plan",
  "isActive": true,
  "createdAt": "2025-12-21T12:00:00Z"
}
```

## Получение списка планов

```bash
curl -X GET "http://localhost:5002/api/v1/plans?pageNumber=1&pageSize=10&isActive=true"
```

**Ответ:**
```json
{
  "items": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "name": "Professional Plan",
      "description": "Профессиональный план",
      "isActive": true
    }
  ],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

## Запуск trial периода

```bash
curl -X POST "http://localhost:5002/api/v1/tenants/123e4567-e89b-12d3-a456-426614174000/trial/start" \
  -H "Content-Type: application/json" \
  -d '{
    "planId": "550e8400-e29b-41d4-a716-446655440000",
    "trialDays": 30
  }'
```

**Ответ:**
```json
{
  "licenseId": "660e8400-e29b-41d4-a716-446655440000",
  "tenantId": "123e4567-e89b-12d3-a456-426614174000",
  "planId": "550e8400-e29b-41d4-a716-446655440000",
  "trialEndsAt": "2026-01-20T12:00:00Z",
  "updatedAt": "2025-12-21T12:00:00Z"
}
```

## Назначение плана арендатору

```bash
curl -X POST "http://localhost:5002/api/v1/tenants/123e4567-e89b-12d3-a456-426614174000/license" \
  -H "Content-Type: application/json" \
  -d '{
    "planId": "550e8400-e29b-41d4-a716-446655440000",
    "expiresAt": "2026-12-21T12:00:00Z"
  }'
```

## Получение лицензии арендатора

```bash
curl -X GET "http://localhost:5002/api/v1/tenants/123e4567-e89b-12d3-a456-426614174000/license"
```

**Ответ:**
```json
{
  "id": "660e8400-e29b-41d4-a716-446655440000",
  "tenantId": "123e4567-e89b-12d3-a456-426614174000",
  "planId": "550e8400-e29b-41d4-a716-446655440000",
  "status": "Active",
  "trialEndsAt": null,
  "expiresAt": "2026-12-21T12:00:00Z",
  "createdAt": "2025-12-21T12:00:00Z",
  "updatedAt": "2025-12-21T12:00:00Z"
}
```

## Приостановка лицензии

```bash
curl -X POST "http://localhost:5002/api/v1/tenants/123e4567-e89b-12d3-a456-426614174000/license/suspend"
```

## Возобновление лицензии

```bash
curl -X POST "http://localhost:5002/api/v1/tenants/123e4567-e89b-12d3-a456-426614174000/license/resume"
```

## Проверка доступа к функции (gRPC)

```csharp
using Grpc.Net.Client;
using Licensing.Contracts.Protos;

var channel = GrpcChannel.ForAddress("http://localhost:5002");
var client = new LicensingFacade.LicensingFacadeClient(channel);

var request = new CheckFeatureAccessRequest
{
    TenantId = "123e4567-e89b-12d3-a456-426614174000",
    FeatureKey = "advanced-reporting"
};

var response = await client.CheckFeatureAccessAsync(request);

if (response.HasAccess)
{
    // Доступ разрешен
}
else
{
    // Доступ запрещен, причина в response.Reason
}
```

## Обновление плана

```bash
curl -X PUT "http://localhost:5002/api/v1/plans/550e8400-e29b-41d4-a716-446655440000" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Updated Plan Name",
    "description": "Updated description",
    "isActive": false
  }'
```

## Удаление плана

```bash
curl -X DELETE "http://localhost:5002/api/v1/plans/550e8400-e29b-41d4-a716-446655440000"
```

