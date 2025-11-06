using Domain.Contracts;
using Domain.Entities;

namespace Presistence
{
    internal static class SpecificationEvluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery; // _dbContext.Products
            // Apply criteria
            if (specifications.Criteria is not null) // Where
                query = query.Where(specifications.Criteria); // _dbContext.Products.Where(p => p.Id == id)
            // Apply sorting
            if (specifications.OrderBy is not null) // OrderBy
                query = query.OrderBy(specifications.OrderBy);
            if (specifications.OrderByDescending is not null) // OrderByDescending
                query = query.OrderByDescending(specifications.OrderByDescending);
            // Apply includes
            if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Count > 0) // Includes
            {
                //foreach (var exp in specifications.IncludeExpressions)
                //    query = query.Include(exp);
                // _dbContext.Products.Include(p => p.ProductBrand).Include(p => p.ProductType)
                // _dbContext.Products.Where(p => p.id == 10).Include(p => p.ProductBrand).Include(p => p.PrandType);
                query = specifications.IncludeExpressions.Aggregate(query ,(currentQuery , expression) => currentQuery.Include(expression) );
               
            }
            // Apply pagination
            if (specifications.IsPagingated) 
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            return query;
        }
    }
}
