using Ardalis.GuardClauses;
using Ardalis.Result;
using Licensing.Contracts.Events;
using Licensing.Domain.Entities;
using Licensing.Domain.Exceptions;
using Licensing.Domain.Interfaces;
using Licensing.Domain.ValueObjects;
using Licensing.Infrastructure.Persistence;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Licensing.Application.Features.Licenses.Commands.StartTrial;

/// <summary>
/// Обработчик команды запуска trial периода.
/// </summary>
public sealed class StartTrialCommandHandler(
    ApplicationDbContext dbContext,
    ITenantLicenseRepository licenseRepository,
    ILogger<StartTrialCommandHandler> logger,
    IIntegrationEventPublisher? eventPublisher = null)
    : IRequestHandler<StartTrialCommand, Result<StartTrialResponse>>
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);
    private readonly ITenantLicenseRepository _licenseRepository = Guard.Against.Null(licenseRepository);
    private readonly ILogger<StartTrialCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<StartTrialResponse>> Handle(
        StartTrialCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);

        _logger.LogInformation(
            "Запуск trial периода для арендатора {TenantId}, план {PlanId}, дней {TrialDays}",
            request.tenantId,
            request.planId,
            request.trialDays);

        try
        {
            var license = await GetOrCreateLicenseAsync(request.tenantId, cancellationToken).ConfigureAwait(false);

            var planId = PlanId.FromGuid(request.planId);
            license.StartTrial(planId, request.trialDays);

            // Публикуем интеграционное событие создания лицензии (если лицензия создана впервые)
            if (eventPublisher is not null)
            {
                try
                {
                    // Используем Mapster для маппинга из доменной сущности в интеграционное событие
                    var integrationEvent = license.Adapt<LicenseCreatedIntegrationEvent>();
                    await eventPublisher.PublishAsync(integrationEvent, cancellationToken).ConfigureAwait(false);
                }
#pragma warning disable CA1031
                catch (Exception ex)
#pragma warning restore CA1031
                {
                    _logger.LogWarning(
                        ex,
                        "Failed to publish LicenseCreatedIntegrationEvent for license {LicenseId}. License was created successfully.",
                        license.Id);
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Trial период успешно запущен для арендатора {TenantId}", request.tenantId);

            return Result<StartTrialResponse>.Success(new StartTrialResponse(
                license.Id,
                license.TenantId.Value,
                license.PlanId!.Value,
                license.TrialEndsAt!.Value,
                license.UpdatedAt.HasValue ? new DateTimeOffset(license.UpdatedAt.Value) : DateTimeOffset.UtcNow));
        }
        catch (LicenseOperationException ex)
        {
            _logger.LogWarning(ex, "Невозможно запустить trial для арендатора {TenantId}", request.tenantId);
            return Result<StartTrialResponse>.Error(ex.Message);
        }
        catch (LicenseStateTransitionException ex)
        {
            _logger.LogWarning(ex, "Невозможно запустить trial для арендатора {TenantId}", request.tenantId);
            return Result<StartTrialResponse>.Error(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка базы данных при запуске trial для арендатора {TenantId}", request.tenantId);
            return Result<StartTrialResponse>.Error("Ошибка при сохранении данных");
        }
#pragma warning disable S2139 // Either log this exception and handle it, or rethrow it with some contextual information
        catch (OperationCanceledException ex)
#pragma warning restore S2139
        {
            _logger.LogWarning(ex, "Операция запуска trial была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при запуске trial");
            return Result<StartTrialResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }

    private async Task<TenantLicense> GetOrCreateLicenseAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenantIdVo = TenantId.FromGuid(tenantId);

        // Используем репозиторий для правильной работы с Value Objects
        var license = await _licenseRepository.GetByTenantIdAsync(tenantIdVo, cancellationToken)
            .ConfigureAwait(false);

        if (license is null)
        {
            license = new TenantLicense(Guid.NewGuid(), tenantIdVo);
            _licenseRepository.Add(license);
        }

        return license;
    }
}
