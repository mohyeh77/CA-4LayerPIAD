using Application.Abstractions;
using Domain.Aggregates.ProductAggregate;
using Domain.Common;
using Infrastrucutre.Persistence;
using Infrastrucutre.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastrucutre;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // بدل ما ابعتها كونفيجريشن من البيلدر بعتها سترينج يمكن تكون فكرة أفضل! ولا إيه
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        // Register your infrastructure services here
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>()); // انتي لزمتك إيه بروح امك؟
        services.AddScoped<IAppDbContext, ApplicationDbContext>();

        return services;
    }
}
