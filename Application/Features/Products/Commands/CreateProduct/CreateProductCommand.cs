using Domain.Aggregates.ProductAggregate;
using MediatR;

namespace Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name,
    decimal Price,
    int CategoryId) : IRequest<int>;
public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _productRepository;
    public CreateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var product = new Product(request.Name, "Default Description", request.Price, 0, request.CategoryId);
        await _productRepository.AddAsync(product, ct);
        return product.Id;
    }
}
