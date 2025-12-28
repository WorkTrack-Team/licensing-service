namespace Licensing.Application.Features.Licenses.Commands.StartTrial.Validators;

using FluentValidation;
using StartTrial;

/// <summary>
/// Валидатор для команды запуска trial периода.
/// </summary>
public sealed class StartTrialCommandValidator : AbstractValidator<StartTrialCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="StartTrialCommandValidator"/>.
    /// </summary>
    public StartTrialCommandValidator()
    {
        RuleFor(x => x.tenantId)
            .NotEmpty()
            .WithMessage("Идентификатор арендатора обязателен для заполнения.");

        RuleFor(x => x.planId)
            .NotEmpty()
            .WithMessage("Идентификатор плана обязателен для заполнения.");

        RuleFor(x => x.trialDays)
            .GreaterThan(0)
            .WithMessage("Количество дней trial периода должно быть больше нуля.")
            .LessThanOrEqualTo(365)
            .WithMessage("Количество дней trial периода не должно превышать 365 дней.");
    }
}
