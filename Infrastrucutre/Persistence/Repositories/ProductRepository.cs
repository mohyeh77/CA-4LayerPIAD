using Domain.Aggregates.ProductAggregate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucutre.Persistence.Repositories;

public class ProductRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task AddAsync(Product entity, CancellationToken ct = default)
    {// مينفعش نكتب return
        await context.products.AddAsync(entity, ct)      ;
    }

    public void Delete(Product entity)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default) => throw new NotImplementedException();
        // how do I return a list of products from the database using Entity Framework Core?
       //await context.products.LoadAsync(ct);
        //return await context.products.All<Product>().ToListAsync(ct);
    

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Product>> GetProductByProductIdAsync(Guid productId)
    {
        throw new NotImplementedException();
    }

    public Task<Product?> GetProductWithCategoryAsync(Guid Productid, int CategoryId)
    {
        throw new NotImplementedException();
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}
