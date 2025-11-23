using FluentValidation;
using ImperialGems.Api.Dtos;

namespace ShopApi.Validation
{
    public class AddToCartRequestValidator : AbstractValidator<AddToCartRequest>
    {
        public AddToCartRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("Invalid product.");

            RuleFor(x => x.Qty)
                .GreaterThan(0).WithMessage("Quantity must be at least 1.")
                .LessThanOrEqualTo(100).WithMessage("Quantity too large.");
        }
    }
}