using ProductCatalogAPI.Utils;

namespace ProductCatalogAPI.Extensions
{
    public static class UtilityExtensions
    {
        /// <summary>
        /// Registra todos os utilitários
        /// </summary>
        public static IServiceCollection AddUtilities(this IServiceCollection services)
        {
            services.AddSingleton<Date>();
            services.AddSingleton<Format>();
            services.AddSingleton<Security>();
            services.AddSingleton<UtilsIndex>();
            return services;
        }
    }
}
