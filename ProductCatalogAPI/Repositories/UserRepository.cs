using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Loaders.DatabaseContext;
using ProductCatalogAPI.Models.Domain;

namespace ProductCatalogAPI.Repositories
{
    public class UserRepository: GenericRepository<User>, IUserRepository
    {
        private readonly ProductCatalogDbContext dbContext;

        public UserRepository(ProductCatalogDbContext dbContext)
        : base(dbContext) { }

        public async Task<User> CreateUser(User user)
        {
            await this.dbContext.AddAsync(user);
            await this.dbContext.SaveChangesAsync();
            return user;
        }

        public Task<User?> GetUserById(int userId)
        {
            throw new NotImplementedException();
        }

        public Task<User> UpdateUser(User user)
        {
            throw new NotImplementedException();
        }
    }
}
