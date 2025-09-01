using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using MediatR;
using FluentValidation;
using System.Reflection;
using Celuweb.ERPCloud.Products.Infrastructure.Extensions;

namespace Celuweb.ERPCloud.Products.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProductsModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Register module infrastructure (DbContext, repositories, etc.)
        services.AddProductsInfrastructure(configuration);

        // Register MediatR for the module
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(
            Assembly.GetAssembly(typeof(Celuweb.ERPCloud.Products.Application.AssemblyMarker))!));

        // Register module validators
        services.AddValidatorsFromAssembly(
            Assembly.GetAssembly(typeof(Celuweb.ERPCloud.Products.Application.AssemblyMarker))!);

        return services;
    }
}
