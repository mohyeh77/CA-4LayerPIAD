using Domain.Aggregates.ProductAggregate;
using Microsoft.EntityFrameworkCore;

namespace Infrastrucutre.Persistence.Repositories;
// ليه أنا شوفت شكل الواجهة باسماء دوال مختلف عن اللي هنا 
// وانا هنا بورث من الواجهة بتاعة IProductRepository
public class ProductRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task AddAsync(Product entity, CancellationToken ct = default)
    {// مينفعش نكتب return
        var map = new Product(entity.Name, entity.Price,entity.CategoryId) ;
        await context.Products.AddAsync(map, ct);
        context.SaveChanges();
        foreach (var product in context.Products)
        {
            Console.WriteLine($"{product.Id}-{product.Name}-{product.Description}");
        }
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

    //var result = context.Products.FirstOrDefaultAsync(d => d.Id == id);
    //    return await result;
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        // Implement the GetByIdAsync
        return await context.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<IEnumerable<Product>> GetProductByProductIdAsync(int productId)
    {
        throw new NotImplementedException("GetProductByProductIdAsync");
    }

    public Task<Product?> GetProductWithCategoryAsync(int Productid, int CategoryId)
    {
        throw new NotImplementedException("GetProductWithCategoryAsync");
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}
