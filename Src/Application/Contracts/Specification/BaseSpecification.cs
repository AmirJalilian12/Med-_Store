using Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts.Specification
{
    public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T,object>>OrderBy { get; private set; }
        public Expression<Func<T,object>>OrderByDesc { get; private set; }
        public Expression<Func<T,bool>> Predicate { get; }
        public List<Expression<Func<T, object>>> Includes { get; } = new();
        //pagination
        public int Take { get; set; }
        public int Skip { get; set; }
        public bool IsPaginationEnabled { get; set; } = true;
        public BaseSpecification()
        {
            
        }
        public BaseSpecification(Expression<Func<T,bool>> predicate)
        {
            Predicate = predicate;
        }
        protected void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }
        protected void AddOrderBy(Expression<Func<T,object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        protected void AddOrderByDesc(Expression<Func<T, object>> orderByDescExpression)
        {
            OrderByDesc = orderByDescExpression;
        }
        protected void ApplyPaging(int skip , int take , bool isPagingEnabled = true)
        {
            Skip = skip;
            Take = take;
            IsPaginationEnabled = isPagingEnabled;
        }
    }
}
