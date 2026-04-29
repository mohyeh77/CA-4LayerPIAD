using Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // 1. تسجيل MediatR
        // بنقوله روح دور في الـ Assembly (المشروع) ده عن أي Handler ونفذه
        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // هنا بنسجل الـ Pipeline Behavior اللي عملناه للـ Validation
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        // 2. تسجيل FluentValidation
        // بنقوله سجل كل الـ Validators اللي موجودة في المشروع ده
        //services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services; // بنرجع الـ services عشان نقدر نعمل Chaining
    }
}
