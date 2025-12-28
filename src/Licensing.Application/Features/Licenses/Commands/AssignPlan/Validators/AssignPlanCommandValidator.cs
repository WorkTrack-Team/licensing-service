namespace Licensing.Application.Features.Licenses.Commands.AssignPlan.Validators;

using FluentValidation;
using AssignPlan;

/// <summary>
/// Валидатор для команды назначения плана.
/// </summary>
public sealed class AssignPlanCommandValidator : AbstractValidator<AssignPlanCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="AssignPlanCommandValidator"/>.
    /// </summary>
    public AssignPlanCommandValidator()
    {
        RuleFor(x => x.tenantId)
            .NotEmpty()
            .WithMessage("Идентификатор арендатора обязателен для заполнения.");

        RuleFor(x => x.planId)
            .NotEmpty()
            .WithMessage("Идентификатор плана обязателен для заполнения.");

        RuleFor(x => x.expiresAt)
            .GreaterThan(DateTimeOffset.UtcNow)
            .WithMessage("Дата истечения лицензии должна быть в будущем.")
            .When(x => x.expiresAt.HasValue);
    }
}
