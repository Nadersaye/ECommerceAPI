
using CWebApplication.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace CWebApplication.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private IProductRepository? _Products;
        private ICategoryRepository? _Categories;
        private IDbContextTransaction? _transactions;
        private readonly ECommerceContext _context;
        public UnitOfWork(ECommerceContext context)
        {
            _context = context;
        }
        public IProductRepository Products  {
            get
            {
                
                
                    _Products ??= new ProductRepository(_context);
                
                return _Products;
            }
        }
        public ICategoryRepository Categories
        {
            get
            {
                
                    _Categories ??= new CategoryRepository(_context);
                
                return _Categories;
            }
        }

        public async Task BeginTransactionsAsync()
        {
           _transactions= await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try{

                await SaveChangesAsync();
                if (_transactions !=null)
                {
                    await _transactions.CommitAsync();
                }
            }
            catch{ 
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transactions !=null)
                {
                    await _transactions.DisposeAsync();
                    _transactions = null;
                }
            }

        }

        public void Dispose()
        {
            _transactions?.Dispose();
            _context.Dispose();
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transactions != null)
            {
                await _transactions.RollbackAsync();
                await _transactions.DisposeAsync();
                _transactions = null;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
