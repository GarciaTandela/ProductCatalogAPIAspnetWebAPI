using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Loaders.DatabaseContext;

namespace ProductCatalogAPI.Extensions
{
    public static class PersistenceExtensions
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<ProductCatalogDbContext>(opts =>
                opts.UseSqlServer(config.GetConnectionString("ProductCatalogConnectionString")));
            // Se tiver migrations separadas, etc.
            return services;
        }
    }
}
