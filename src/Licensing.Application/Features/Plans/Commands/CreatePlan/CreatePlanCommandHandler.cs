using Ardalis.Result;
using Licensing.Domain.Entities;
using Licensing.Domain.ValueObjects;
using Licensing.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace Licensing.Application.Features.Plans.Commands.CreatePlan;

/// <summary>
/// Обработчик команды создания плана.
/// </summary>
public sealed class CreatePlanCommandHandler(
    ApplicationDbContext dbContext,
    ILogger<CreatePlanCommandHandler> logger)
    : IRequestHandler<CreatePlanCommand, Result<CreatePlanResponse>>
{
    private readonly ApplicationDbContext _dbContext = Guard.Against.Null(dbContext);
    private readonly ILogger<CreatePlanCommandHandler> _logger = Guard.Against.Null(logger);

    /// <inheritdoc />
    public async Task<Result<CreatePlanResponse>> Handle(
        CreatePlanCommand request,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);

        _logger.LogInformation("Создание тарифного плана: {Name}", request.name);

        try
        {
            var planName = PlanName.FromString(request.name);
            var plan = new Plan(Guid.NewGuid(), planName, request.description, request.isActive);

            _dbContext.Plans.Add(plan);
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("План {PlanId} успешно создан", plan.Id);

            return Result<CreatePlanResponse>.Success(new CreatePlanResponse(
                plan.Id,
                plan.Name.Value,
                plan.IsActive,
                plan.CreatedAt));
        }
#pragma warning disable S2139 // Either log this exception and handle it, or rethrow it with some contextual information
        catch (OperationCanceledException ex)
#pragma warning restore S2139
        {
            _logger.LogWarning(ex, "Операция создания плана была отменена");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Неожиданная ошибка при создании плана");
            return Result<CreatePlanResponse>.Error("Внутренняя ошибка при обработке запроса");
        }
    }
}
