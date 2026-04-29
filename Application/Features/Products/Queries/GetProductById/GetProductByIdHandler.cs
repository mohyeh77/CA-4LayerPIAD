using Domain.Aggregates.ProductAggregate;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Products.Queries.GetProductById;

public class GetProductByIdHandler(IProductRepository repository) : IRequestHandler<GetProductByIdQuery, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new GeneralException<Product>("Product not found:");
        // هو ليه انا برجع على طول الرد بالشكل دهـ 
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.CategoryId,
            product.CreatedAt
            );
    }
}