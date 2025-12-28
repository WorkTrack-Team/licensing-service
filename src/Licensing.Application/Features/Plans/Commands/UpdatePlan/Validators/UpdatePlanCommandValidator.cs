namespace Licensing.Application.Features.Plans.Commands.UpdatePlan.Validators;

using FluentValidation;
using UpdatePlan;

/// <summary>
/// Валидатор для команды обновления тарифного плана.
/// </summary>
public sealed class UpdatePlanCommandValidator : AbstractValidator<UpdatePlanCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="UpdatePlanCommandValidator"/>.
    /// </summary>
    public UpdatePlanCommandValidator()
    {
        RuleFor(x => x.planId)
            .NotEmpty()
            .WithMessage("Идентификатор плана обязателен для заполнения.");

        RuleFor(x => x.name)
            .MaximumLength(200)
            .WithMessage("Название плана не должно превышать 200 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.name));

        RuleFor(x => x.description)
            .MaximumLength(1000)
            .WithMessage("Описание плана не должно превышать 1000 символов.")
            .When(x => x.description is not null);
    }
}
