using Ecommerce.ProductService.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Ecommerce.ProductService.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static void ConfigureDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ProductServiceContext");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'ProductServiceContext' was not found. Confirm appsettings.json or environment variables.");
        }

        // Register the NpgsqlDataSource explicitly
        services.AddSingleton<NpgsqlDataSource>(provider =>
            new NpgsqlDataSourceBuilder(connectionString).EnableDynamicJson().Build());

        services.AddDbContext<ProductServiceDbContext>((provider, opt) => opt
            .UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>())
            .UseSnakeCaseNamingConvention());

        // Use GetRequiredService so missing registration fails fast
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ProductServiceDbContext>());
    }
}

