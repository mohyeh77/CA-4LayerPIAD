using Application.Features.Products.Queries.GetProductById;
using Domain.Aggregates.ProductAggregate;
using MediatR;

namespace Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(): IRequest<List<ProductResponse>>;

public class GetProductsHandler(IProductRepository repository) : IRequestHandler<GetProductsQuery, List<ProductResponse>>
{
    public async Task<List<ProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var allProducts = await repository.GetAllAsync(cancellationToken);
        return allProducts.Select(productRes => new ProductResponse(
            productRes.Id,
            productRes.Name,
            productRes.Price,
            productRes.CategoryId,
            productRes.CreatedAt
            )).ToList();
    }
}