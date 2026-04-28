using Domain.Common;

namespace Domain.Aggregates.ProductAggregate;

public interface IProductRepository: IRepository<Product>
{
    Task<IEnumerable<Product>> GetProductByProductIdAsync(Guid productId);
    Task<Product?> GetProductWithCategoryAsync(Guid Productid, int CategoryId);

}
