using Microsoft.AspNetCore.Builder;

namespace Celuweb.ERPCloud.Products.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseProductsModule(this IApplicationBuilder app)
    {
        // Module-specific pipeline configuration if required
        return app;
    }
}
