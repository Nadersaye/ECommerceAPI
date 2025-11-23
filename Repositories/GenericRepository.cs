
using CWebApplication.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CWebApplication.Repositories
{
    public class GenericRepository<T> : IGenaricRepository<T> where T : class
    {
        protected readonly ECommerceContext _context;
        protected readonly DbSet<T> _dbSet;
        public GenericRepository(ECommerceContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            
             await _dbSet.AddAsync(entity);
            
        }

        public async Task DeleteAsync(T entity)
        {
            
            _dbSet.Remove(entity);
            await Task.CompletedTask;

        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public Task<T?> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> quary= _dbSet;
            foreach (var include in includes)
            {
                quary = quary.Include(include);
            }
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, "Id");
            var constant = Expression.Constant(id);
            var equality = Expression.Equal(property, constant);
            var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);
            return quary.AsNoTracking().FirstOrDefaultAsync(lambda);

        }

        public async Task UpdateAsync(T entity)
        {
             _dbSet.Update(entity);
            await Task.CompletedTask;
        }
    }
}
