using FluentValidation;

namespace ImperialGems.Api.Validation
{
    public class CreateProductRequest
    {
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Metal { get; set; } = "";
        public string Color { get; set; } = "";
        public string Gemstone { get; set; } = "";
        public string GemCut { get; set; } = "";
        public decimal GemCarat { get; set; }
        public string Size { get; set; } = "";
        public decimal WeightGr { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string MainImageUrl { get; set; } = "";
    }

    public class CreateProductValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Sku).NotEmpty().MaximumLength(64);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(256);
            RuleFor(x => x.Category).NotEmpty().MaximumLength(64);
            RuleFor(x => x.Metal).NotEmpty().MaximumLength(64);
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        }
    }
}