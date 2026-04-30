using Domain.Aggregates.ProductAggregate;

namespace Application.Features.Products.Queries;
// 3. Manualy Mapping organized and effecient way to map the Product entity to ProductResponse DTO. This approach is more maintainable and readable, especially when dealing with complex mappings or transformations.
// we should add Description and StockQuantity to the ProductResponse record if we want to return them in the response. For now, we will keep it simple with the existing properties.
// or not?
// 4. we can use AutoMapper to map the Product entity to ProductResponse DTO. This approach is more efficient and less error-prone, especially when dealing with large objects or complex mappings. But for now, we will keep it simple with the manual mapping approach.
public record ProductResponse(int Id, string Name, decimal Price, int CategoryId, DateOnly CreatedAt)
{
    public static ProductResponse FromEntity(Product product) => new 
        ProductResponse(product.Id, product.Name, product.Price, product.CategoryId, product.CreatedAt);
}


