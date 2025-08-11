using System.Linq.Expressions;

namespace ProductCatalogAPI.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        /// <summary>Retorna o DbSet puro, para LINQ completo (Include, AsQueryable, etc).</summary>
        IQueryable<TEntity> Query { get; }

        /// <summary>Retorna o DbSet sem tracking.</summary>
        IQueryable<TEntity> QueryNoTracking { get; }

        Task<TEntity> AddAsync(TEntity entity);
        Task AddRangeAsync(IEnumerable<TEntity> entities);

        TEntity Update(TEntity entity);
        void Remove(TEntity entity);
        void RemoveRange(IEnumerable<TEntity> entities);

        Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate);

        Task<IReadOnlyList<TEntity>> ListAsync(
            Expression<Func<TEntity, bool>>? predicate = null);

        /// <summary>Salva todas as mudanças no contexto.</summary>
        Task<int> SaveChangesAsync();
    }

}
