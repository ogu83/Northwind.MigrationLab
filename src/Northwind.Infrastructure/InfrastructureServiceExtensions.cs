using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Northwind.Application.Abstractions;
using Northwind.Application.Services;
using Northwind.Infrastructure.Options;
using Northwind.Infrastructure.Persistence;
using Northwind.Infrastructure.Queries;
using Northwind.Infrastructure.Workers;

namespace Northwind.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<NorthwindDbContext>((sp, options) =>
        {
            var dbOptions = sp.GetRequiredService<IOptions<DatabaseOptions>>().Value;
            options.UseSqlServer(dbOptions.ConnectionString);
        });

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderReadQueries, OrderReadQueries>();
        services.AddScoped<IOrderService, OrderService>();

        // ✅ ImportChannel registered as both itself (so ImportWorker can
        // access Reader) and as IImportQueue (so endpoints can enqueue).
        services.AddSingleton<ImportChannel>();
        services.AddSingleton<IImportQueue>(sp => sp.GetRequiredService<ImportChannel>());
        services.AddHostedService<ImportWorker>();

        return services;
    }
}
