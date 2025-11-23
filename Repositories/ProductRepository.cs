using CWebApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace CWebApplication.Repositories
{
    public class ProductRepository : GenericRepository<Product>,IProductRepository
    {
        
        public ProductRepository(ECommerceContext context) : base(context) {
            
        }

        public Task<Product> GetProductByNameAsync(string name)
        {
            return _dbSet.FirstOrDefaultAsync(p => p.Name == name);
        }

       
        
    }
}
