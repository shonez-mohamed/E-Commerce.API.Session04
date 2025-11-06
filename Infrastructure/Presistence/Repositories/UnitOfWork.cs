using Domain.Contracts;
using Domain.Entities;
using Presistence.Data;
using System.Collections.Concurrent;


namespace Presistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        //private Dictionary<string, object> _repositories;
        private ConcurrentDictionary<string, object> _repositories;
        public UnitOfWork(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new();
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
            => (IGenericRepository<TEntity, TKey>) _repositories.GetOrAdd(typeof(TEntity).Name , (_) => new GenericRepository<TEntity, TKey>(_dbContext));
               
        //{
        // return new GenericRepository<TEntity, TKey>(_dbContext); // Many Opject Creation
        // Dictionary ==> Collection [Key , Value]
        // Key : NameOfEntity [Product] ==> String
        // Value : Object of generic repo
        // Product : new GenericRepository<Product, int>()
        // Dictionary<string, object>
        //var key = typeof(TEntity).Name; // Product [string]
        //if (!_repositories.ContainsKey(key))
        //    _repositories[key] = new GenericRepository<TEntity, TKey>(_dbContext);
        //return (IGenericRepository < TEntity, TKey >) _repositories[key] ;
        //}

        public async Task<int> SaveChangesAsync()
         => await _dbContext.SaveChangesAsync();
    }
}
