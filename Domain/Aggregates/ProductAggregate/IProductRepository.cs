using Domain.Common;

namespace Domain.Aggregates.ProductAggregate;

public interface IProductRepository: IRepository<Product>
{
    Task<IEnumerable<Product>> GetProductByProductIdAsync(int productId);
    Task<Product?> GetProductWithCategoryAsync(int Productid, int CategoryId);

}
