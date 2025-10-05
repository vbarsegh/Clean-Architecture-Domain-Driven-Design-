using Application.DTOs.Products;
using FluentValidation;

namespace Application.Validators
{
    public class ProductUpdateDtoValidator : AbstractValidator<ProductUpdateDto>
    {
        public ProductUpdateDtoValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Product name cannot be empty.");

            RuleFor(p => p.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");

            RuleFor(p => p.CategoryIds)
                .NotNull().WithMessage("Categories cannot be null.")
                .Must(c => c.Count >= 2 && c.Count <= 3)
                .WithMessage("Product must have 2 or 3 categories.");
        }
    }
}
