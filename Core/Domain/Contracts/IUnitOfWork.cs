using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        // Complete , SaveChangesAsync
        Task<int> SaveChangesAsync();
        // 2] Method return obj from generic repo [Entity]
        // new GenericRepo<Product , int>
        // new GenericRepo<Order , Guid>
        // new GenericRepo<User , string>
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;

    }
}
