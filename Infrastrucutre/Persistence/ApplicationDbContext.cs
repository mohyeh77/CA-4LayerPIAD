using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Aggregates.CustomerAggregate;
using Domain.Aggregates.OrderAggregate;
using Domain.Aggregates.ProductAggregate;
using Domain.Aggregates.UserAggreagte;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastrucutre.Persistence;

public class ApplicationDbContext : DbContext, IUnitOfWork, IAppDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)    {    }

    public DbSet<Product> Products { get ; set ; }
    public DbSet<Order> orders => Set<Order>();
    public DbSet<Order> Orders { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
    public override async Task<int> SaveChangesAsync(CancellationToken ct)
    { 
        foreach (var entry in ChangeTracker.Entries<Product>())
        {
            if(entry.State == EntityState.Added)
            {
                // السطر دهـ لو هقدر أوصل للحقول الأساسية
                // reflection - casting 
                entry.Property("CreatedAt").CurrentValue = DateOnly.FromDateTime(DateTime.Now);
            }
        }
        return await base.SaveChangesAsync(ct);
    }
}
