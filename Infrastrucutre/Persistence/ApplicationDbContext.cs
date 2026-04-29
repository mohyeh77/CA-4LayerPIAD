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
}
