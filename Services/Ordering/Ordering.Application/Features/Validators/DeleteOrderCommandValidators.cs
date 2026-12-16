using FluentValidation;
using Ordering.Application.Features.Commands.DeleteOrder;

namespace Ordering.Application.Features.Validators
{
    public class DeleteOrderCommandValidators:AbstractValidator<DeleteOrderCommand>
    {
        public DeleteOrderCommandValidators()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .NotNull()
                .WithMessage("{Id} is required")
                .GreaterThan(0)
                .WithMessage("{Id} must be a positive number");
        }
    }
}
