using Domain.Aggregates.ProductAggregate;
using Microsoft.EntityFrameworkCore;

namespace Infrastrucutre.Persistence.Repositories;

public class ProductRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task AddAsync(Product entity, CancellationToken ct = default)
    {// مينفعش نكتب return
        await context.Products.AddAsync(entity, ct)      ;
    }

    public void Delete(Product entity)
    {
        throw new NotImplementedException();
    }
    // هتتنفذ لما نعمل call لل function دي من ال application layer
    // كان بيدور عليها بس كان معمولها اكسبشن لحد ما ننفذها
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Products.AsNoTracking().ToListAsync();
    }
        // how do I return a list of products from the database using Entity Framework Core?
       //await context.products.LoadAsync(ct);
        //return await context.products.All<Product>().ToListAsync(ct);
    

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Product>> GetProductByProductIdAsync(int productId)
    {
        throw new NotImplementedException();
    }

    public Task<Product?> GetProductWithCategoryAsync(int Productid, int CategoryId)
    {
        throw new NotImplementedException();
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}
