using ProductCatalogAPI.Middlewares;

namespace ProductCatalogAPI.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IServiceCollection AddCustomMiddlewares(this IServiceCollection services)
        {
            services.AddScoped<ExceptionHandler>();
            // outros middlewares se tiver…
            return services;
        }

        public static IApplicationBuilder UseCustomMiddlewares(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionHandler>();
            // app.UseMiddleware<AnotherMiddleware>();
            return app;
        }
    }
}
