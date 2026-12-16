using FluentValidation;
using Ordering.Application.Features.Commands.UpdateOrder;

namespace Ordering.Application.Features.Validators
{
    public class UpdateOrderCommandValidators:AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidators()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .NotNull()
                .WithMessage("{Id} is required")
                .GreaterThan(0)
                .WithMessage("{Id} must be a positive number");

            RuleFor(x => x.UserName)
                .NotEmpty()
                .WithMessage("{UserName} is required")
                .NotNull()
                .MaximumLength(70)
                .WithMessage("{UserName} must not exceed 70 characters");

            RuleFor(x => x.TotalPrice)
                .NotEmpty()
                .WithMessage("{TotalPrice} is required")
                .GreaterThanOrEqualTo(0)
                .WithMessage("{TotalPrice} must be more than 0");

            RuleFor(x => x.EmailAddress)
                .NotEmpty()
                .NotNull()
                .WithMessage("{EmailAddress} is required");

            RuleFor(x => x.FirstName)
                .NotEmpty()
                .NotNull()
                .WithMessage("{FirstName} is required");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .NotNull()
                .WithMessage("{LastName} is required");
        }
    }
}
