using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Celuweb.ERPCloud.Products.Domain.Abstractions;
using Celuweb.ERPCloud.Products.Application.Interfaces;
using Celuweb.ERPCloud.Products.Infrastructure.Persistence;
using Celuweb.ERPCloud.Products.Infrastructure.Persistence.Repositories;
using Celuweb.ERPCloud.Products.Infrastructure.Models;
using Celuweb.ERPCloud.SharedKernel.Interfaces;

namespace Celuweb.ERPCloud.Products.Infrastructure.Extensions;

/// <summary>
/// Extensiones para configurar servicios del mÃ³dulo Products
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Agrega servicios del mÃ³dulo Products
    /// </summary>
    public static IServiceCollection AddProductsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrar DbContext base (para scaffold y migraciones)
        services.AddDbContext<Models.ProductsDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(Models.ProductsDbContext).Assembly.FullName)));

        // Registrar DbContext extendido (para operaciones con UnitOfWork)
        services.AddDbContext<ProductsExtendedDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(Models.ProductsDbContext).Assembly.FullName)));

        // Registrar IUnitOfWork usando el DbContext extendido
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ProductsExtendedDbContext>());

        // Registrar repositorios (usar DbContext extendido para operaciones CUD)
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductReadRepository, ProductReadRepository>();
        // NO registrar repositorio de reportes separado - se unifica en ProductReadRepository

        return services;
    }
}
