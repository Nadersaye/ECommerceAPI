using CWebApplication.Models;

namespace CWebApplication.Repositories
{
    public interface  IProductRepository:IGenaricRepository<Product>
    {
       
        Task<Product> GetProductByNameAsync(string name);
        
    }
}
