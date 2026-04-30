using Domain.Aggregates.CustomerAggregate;
using Domain.Aggregates.OrderAggregate;
using Domain.Aggregates.ProductAggregate;
using Domain.Aggregates.UserAggreagte;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions;

public interface IAppDbContext
{
    // هنا هنعمل ال DbSet  للجداول اللي عايزينها تروح لقاعدة البيانات 
    DbSet<Product> Products { get; set; }
    DbSet<Order> Orders { get; set; }
    DbSet<Customer> Customers { get; set; }
    DbSet<Category> Categories { get; set; }
    DbSet<User> Users { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
    

