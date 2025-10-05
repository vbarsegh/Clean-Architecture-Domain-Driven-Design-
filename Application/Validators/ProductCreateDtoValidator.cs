using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Products;
using FluentValidation;

namespace Application.Validators
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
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
