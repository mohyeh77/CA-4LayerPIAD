using Application.Abstractions; // أو مكان الـ IAppDbContext
using Application.Features.Products.Queries;
using Application.Validators;
using Domain.Aggregates.ProductAggregate;
using Domain.Entities;
using Domain.Exceptions;
using FluentValidation;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _productRepository;
    private readonly IAppDbContext _appDbContext;

    public CreateProductCommandHandler(IProductRepository productRepository, IAppDbContext _context)
    {
        _productRepository = productRepository;
        _appDbContext = _context;
    }
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        // Validate the request using the CreateProductValidator
        // You can use the Validate method to validate the request before processing it
        var validationResult = await new CreateProductValidator().ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            throw new GeneralException<CreateProductCommand>(validationResult.Errors.ToString());
        }
        // want to map request to ProductResponse 
        // want to map request to ProductResponse
        // How?
        // You can use AutoMapper or manually map the properties from the request to the Product entity. Here's an example of manual mapping:
        // ProductResponse(int Id, string Name, decimal Price, int CategoryId, DateOnly CreatedAt)
        // var pro = new ProductResponse(request.description, request.price, request.categoryId, request.stockQuantity); 
        // مش لاقي الـ ID لما عملت productrespojse 
        var product = new Product(request.name, request.description, request.price, request.categoryId, request.stockQuantity);
        await _productRepository.AddAsync(product, ct);
        // check if _appDbContext not null
        // can I call Validate method here to validate the product before saving it to the database
        // implement the validation..
        if (_appDbContext is not null)
            await _appDbContext.SaveChangesAsync(ct); // خلاص اشتغلت بص مش بيحفظ على الداتا بيز
        return product.Id;
    }
}