using Domain.Aggregates.OrderAggregate;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Aggregates.ProductAggregate;

public interface IProductRepository: IRepository<Product>
{
    Task<IEnumerable<Product>> GetProductByProductIdAsync(Guid productId);
    Task<Product?> GetProductWithCategoryAsync(Guid Productid, int CategoryId);

}
