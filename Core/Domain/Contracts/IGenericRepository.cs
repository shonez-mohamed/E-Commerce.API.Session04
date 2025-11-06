using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IGenericRepository<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        // GetAll
        Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false);
        //Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity , object>> excpression);
        // GetById
        Task<TEntity?> GetByIdAsync(TKey id);
        // Add
        Task AddAsync(TEntity entity);
        // Remove 
        void Delete(TEntity entity);
        // Update
        void Update(TEntity entity);
        #region Specifications
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey> specifications);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications);
        Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications);
        #endregion
    }
}
