using FluentValidation;
using Ordering.Application.Features.Commands.CheckoutOrder.CheckoutOrder;

namespace Ordering.Application.Features.Validators
{
    public class CheckoutOrderCommandValidators:AbstractValidator<CheckoutOrderCommand>
    {
        public CheckoutOrderCommandValidators()
        {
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
