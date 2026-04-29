using Domain.Aggregates.ProductAggregate;

namespace Application.Features.Products.Queries.GetProductById;
// 3. Manualy Mapping organized and effecient way to map the Product entity to ProductResponse DTO. This approach is more maintainable and readable, especially when dealing with complex mappings or transformations.
public record ProductResponse(int Id, string Name, decimal Price, int CategoryId, DateOnly CreatedAt)
{
    public static ProductResponse FromEntity(Product product) => new 
        ProductResponse(product.Id, product.Name, product.Price, product.CategoryId, product.CreatedAt);
}


