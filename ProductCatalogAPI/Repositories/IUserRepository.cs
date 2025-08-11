using ProductCatalogAPI.Loaders.DatabaseContext;
using ProductCatalogAPI.Models.Domain;

namespace ProductCatalogAPI.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetUserById(int userId);
        Task<User> CreateUser(User user);
        Task<User> UpdateUser(User user);
    }
}
