using Application.Features.Products.Queries.GetProductById;
using Domain.Aggregates.ProductAggregate;
using MediatR;

namespace Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(string? SearchTerm): IRequest<List<ProductResponse>>;

public class GetProductsHandler(IProductRepository repository) : IRequestHandler<GetProductsQuery, List<ProductResponse>>
{
    public async Task<List<ProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await repository.GetAllAsync(cancellationToken);
        return products.Select(product => new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.CategoryId
            )).ToList();
    }
}