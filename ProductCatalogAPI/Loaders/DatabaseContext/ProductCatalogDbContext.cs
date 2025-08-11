using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Models.Domain;

namespace ProductCatalogAPI.Loaders.DatabaseContext
{
    public class ProductCatalogDbContext: DbContext
    {
        public ProductCatalogDbContext(DbContextOptions<ProductCatalogDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Difficulties
            // Easy, Medium, Hard
            List<Category> categories = new List<Category>()
            {
                new Category() 
                { 
                    Id = 1, // Explicitly set Id for easier reference
                    Name = "Electronics"
                },
                new Category()
                {
                    Id = 2,
                    Name = "Apparel"
                },
                new Category()
                {
                    Id = 3,
                    Name = "Home & Kitchen"
                },
                new Category()
                {
                    Id = 4,
                    Name = "Beauty & Personal Care"
                },
                new Category()
                {
                    Id = 5,
                    Name = "Sports & Outdoors"
                },
            };

            // Seed difficulties to the database
            modelBuilder.Entity<Category>().HasData(categories);
        }
    }
}
