using ProductCatalogAPI.Services.Auth;

namespace ProductCatalogAPI.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            // Interfaces + implementações
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
