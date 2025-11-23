using System.Linq.Expressions;

namespace CWebApplication.Repositories
{
    public interface IGenaricRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);

        Task<T?> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes); 

        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}
