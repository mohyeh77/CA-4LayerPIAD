using Domain.Aggregates.ProductAggregate;
using MediatR;

namespace Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name,
    decimal Price,
    int CategoryId) : IRequest<Guid>;
public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _productRepository;
    public CreateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(request.Name, "Default Description", request.Price, 0, request.CategoryId);
        await _productRepository.AddAsync(product, cancellationToken);
        return product.Id;
    }
}
