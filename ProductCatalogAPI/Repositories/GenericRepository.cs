using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ProductCatalogAPI.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : class
    {
        protected readonly DbContext _context;
        public GenericRepository(DbContext context)
            => _context = context;

        // 1) Expor o DbSet diretamente:
        public IQueryable<TEntity> Query
            => _context.Set<TEntity>();

        public IQueryable<TEntity> QueryNoTracking
            => _context.Set<TEntity>().AsNoTracking();

        // 2) CRUD básico:
        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            await _context.Set<TEntity>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public TEntity Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
            return entity;
        }

        public void Remove(TEntity entity)
            => _context.Set<TEntity>().Remove(entity);

        public void RemoveRange(IEnumerable<TEntity> entities)
            => _context.Set<TEntity>().RemoveRange(entities);

        // 3) Consultas genéricas:
        public async Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate)
            => await _context.Set<TEntity>()
                             .FirstOrDefaultAsync(predicate);

        public async Task<IReadOnlyList<TEntity>> ListAsync(
            Expression<Func<TEntity, bool>>? predicate = null)
        {
            var query = _context.Set<TEntity>().AsQueryable();
            if (predicate != null)
                query = query.Where(predicate);
            return await query.ToListAsync();
        }

        // 4) Salvar mudanças “manualmente”:
        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }

}
