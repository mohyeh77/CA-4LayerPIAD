using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.Products.Commands.CreateProduct;
using Domain.Aggregates.ProductAggregate;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Validators;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        // 2. القواعد توضع هنا داخل الـ Constructor
        Console.WriteLine("Validator initialized.");
        RuleFor(p => p.name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(100).WithMessage("Product name must not exceed 100 characters.");

        RuleFor(p => p.price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");

        RuleFor(p => p.categoryId)
            .GreaterThan(0).WithMessage("Category ID must be greater than zero.");
    }
}
