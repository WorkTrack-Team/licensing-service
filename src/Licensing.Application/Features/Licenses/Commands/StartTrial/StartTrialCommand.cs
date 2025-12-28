using Ardalis.Result;

namespace Licensing.Application.Features.Licenses.Commands.StartTrial;

/// <summary>
/// Команда для запуска trial периода для арендатора.
/// </summary>
public sealed record StartTrialCommand(
    Guid tenantId,
    Guid planId,
    int trialDays) : IRequest<Result<StartTrialResponse>>;
