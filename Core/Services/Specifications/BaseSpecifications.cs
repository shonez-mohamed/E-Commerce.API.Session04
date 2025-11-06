using Domain.Contracts;
using Domain.Entities;
using System.Linq.Expressions;

namespace Services.Specifications
{
    internal abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Criteria [Where]
        protected BaseSpecifications(Expression<Func<TEntity, bool>>? criteria)
        {
            Criteria = criteria;
        }

        public Expression<Func<TEntity, bool>>? Criteria { get; private set; } 
        #endregion

        #region Include
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = new();


        // AddIncludes(p => p.ProductBrand)
        // AddIncludes(p => p.ProductType)
        protected void AddIncludes(Expression<Func<TEntity, object>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);
        }
        #endregion

        #region Sorting [OrderBy - OrderByDescending]
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
        protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression) => OrderBy = orderByExpression;

        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescindingExpression) => OrderByDescending = orderByDescindingExpression;

        #endregion

        #region Pagination [Skip - Take]
        public int Skip { get; private set; }
        public int Take { get; private set; }
        public bool IsPagingated { get; private set; }
        protected void ApplyPagination(int pageSize , int pageIndex)
        {
            // pageSize = 10 , pageIndex = 2
            IsPagingated = true;
            Take = pageSize; // 10 Take the second 10 products
            Skip = (pageIndex - 1) * pageSize; // (2 - 1) * 10 = 10 Skip the first 10 products
        }
        #endregion

    }
}
