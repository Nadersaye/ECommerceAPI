using CWebApplication.Models;

namespace CWebApplication.Repositories
{
    public class CategoryRepository:GenericRepository<Category>,ICategoryRepository
    {
        public CategoryRepository(ECommerceContext context):base(context)
        {
        }
    
    }
}
