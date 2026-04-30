using Domain.Aggregates.ProductAggregate;
using MediatR;

namespace Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    decimal Price,
    string Description,
    int CategoryId,
    int stockQuantity
    ) : IRequest<int>;

public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _productRepository;
    public CreateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        // is the parameter order important in this step
        var product = new Product(request.Name,  request.Description, request.Price, request.CategoryId, request.stockQuantity);
        await _productRepository.AddAsync(product, ct);
        return product.Id;
    }
}
