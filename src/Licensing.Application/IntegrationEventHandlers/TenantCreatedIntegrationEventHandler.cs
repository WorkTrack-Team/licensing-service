namespace Licensing.Application.IntegrationEventHandlers;

using Ardalis.GuardClauses;
using DotNetCore.CAP;
using Identity.Contracts.Events;
using Licensing.Application.Features.Licenses.Commands.StartTrial;
using Licensing.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Обработчик интеграционного события создания арендатора.
/// Автоматически создает базовую лицензию (trial) для нового арендатора.
/// </summary>
[IntegrationEventHandler("identity.tenant.created.v1", "Автоматическое создание базовой лицензии для нового арендатора")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "Integration event handler naming convention")]
public sealed class TenantCreatedIntegrationEventHandler(
    ISender sender,
    IPlanRepository planRepository,
    IConfiguration configuration,
    ILogger<TenantCreatedIntegrationEventHandler> logger)
    : IIntegrationEventHandler<TenantCreatedIntegrationEvent>, ICapSubscribe
{
    /// <summary>
    /// Обрабатывает событие создания арендатора.
    /// </summary>
    /// <param name="event">Событие создания арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    [CapSubscribe("identity.tenant.created.v1")]
    public async Task HandleAsync(TenantCreatedIntegrationEvent @event, CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(@event);

        try
        {
            logger.LogInformation(
                "Received tenant created event: TenantId={TenantId}, Name={Name}, Slug={Slug}",
                @event.TenantId,
                @event.Name,
                @event.Slug);

            // Получаем ID плана по умолчанию из конфигурации или БД
            Guid? defaultPlanId = null;

            // Сначала пытаемся получить из конфигурации
            string? configuredPlanId = configuration["Licensing:DefaultTrialPlanId"];
            if (!string.IsNullOrWhiteSpace(configuredPlanId) && Guid.TryParse(configuredPlanId, out Guid parsedPlanId))
            {
                defaultPlanId = parsedPlanId;
                logger.LogDebug("Using default trial plan ID from configuration: {PlanId}", defaultPlanId);
            }

            // Если не нашли в конфигурации, ищем первый активный план в БД
            if (!defaultPlanId.HasValue)
            {
                var activePlans = await planRepository.GetActivePlansAsync(cancellationToken).ConfigureAwait(false);
                if (activePlans.Count > 0)
                {
                    defaultPlanId = activePlans[0].Id;
                    logger.LogDebug("Using first active plan as default trial plan: {PlanId}", defaultPlanId);
                }
            }

            if (!defaultPlanId.HasValue || defaultPlanId.Value == Guid.Empty)
            {
                logger.LogWarning(
                    "Default trial plan ID is not configured and no active plans found. Skipping automatic license creation for tenant {TenantId}",
                    @event.TenantId);
                return;
            }

            // Создаем trial лицензию с планом по умолчанию (14 дней trial)
            var command = new StartTrialCommand(
                @event.TenantId,
                defaultPlanId.Value,
                14);

            var result = await sender.Send(command, cancellationToken);

            if (result.IsSuccess)
            {
                logger.LogInformation(
                    "Trial license created for tenant: TenantId={TenantId}, LicenseId={LicenseId}",
                    @event.TenantId,
                    result.Value.licenseId);
            }
            else
            {
                logger.LogWarning(
                    "Failed to create trial license for tenant {TenantId}: {Errors}",
                    @event.TenantId,
                    string.Join(", ", result.Errors));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to create trial license for tenant: TenantId={TenantId}",
                @event.TenantId);

            // Пробрасываем исключение для повторной попытки CAP
            throw new InvalidOperationException(
                $"Failed to create trial license for tenant {@event.TenantId}: {ex.Message}",
                ex);
        }
    }
}
