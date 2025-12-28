namespace Licensing.Application.Features.Plans.Commands.CreatePlan.Validators;

using FluentValidation;
using CreatePlan;

/// <summary>
/// Валидатор для команды создания тарифного плана.
/// </summary>
public sealed class CreatePlanCommandValidator : AbstractValidator<CreatePlanCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="CreatePlanCommandValidator"/>.
    /// </summary>
    public CreatePlanCommandValidator()
    {
        RuleFor(x => x.name)
            .NotEmpty()
            .WithMessage("Название плана обязательно для заполнения.")
            .MaximumLength(200)
            .WithMessage("Название плана не должно превышать 200 символов.");

        RuleFor(x => x.description)
            .MaximumLength(1000)
            .WithMessage("Описание плана не должно превышать 1000 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.description));
    }
}
