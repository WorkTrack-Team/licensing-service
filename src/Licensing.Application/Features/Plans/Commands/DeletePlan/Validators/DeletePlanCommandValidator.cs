namespace Licensing.Application.Features.Plans.Commands.DeletePlan.Validators;

using FluentValidation;
using DeletePlan;

/// <summary>
/// Валидатор для команды удаления тарифного плана.
/// </summary>
public sealed class DeletePlanCommandValidator : AbstractValidator<DeletePlanCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="DeletePlanCommandValidator"/>.
    /// </summary>
    public DeletePlanCommandValidator()
    {
        RuleFor(x => x.planId)
            .NotEmpty()
            .WithMessage("Идентификатор плана обязателен для заполнения.");
    }
}
