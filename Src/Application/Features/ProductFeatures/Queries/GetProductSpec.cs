using Application.Contracts.Specification;
using Application.Features.ProductFeatures.Queries.GetAllProducts;
using Application.Wrappers;
using Domain.Entities.ProductEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ProductFeatures.Queries
{
    public class GetProductSpec : BaseSpecification<Product>
    {
        public GetProductSpec(GetAllProductQuery specParams) : base(Expression.ExpressionSpec(specParams))
        {
            AddInclude(x => x.ProductBrand);
            AddInclude(x => x.productType);
            if(specParams.TypeSort == TypeSort.Desc)
            {
                switch (specParams.Sort)
                {
                    case 1:
                        AddOrderByDesc(x => x.Title);
                        break;
                    case 2:
                        AddOrderByDesc(x => x.productType.Title);
                        break;
                    default:
                        AddOrderByDesc(x=>x.Title);
                        break;
                }
            }
            else
            {
                switch (specParams.Sort)
                {
                    case 1:
                        AddOrderBy(x => x.Title);
                        break;
                    case 2:
                        AddOrderBy(x => x.productType.Title);
                        break;
                }
            }
            ApplyPaging(specParams.PageSize *(specParams.PageIndex -1) , specParams.PageSize , true);
        }
        public GetProductSpec(int id) : base(x=>x.Id ==id)
        {
            AddInclude(x => x.ProductBrand);
            AddInclude(x => x.productType);
        }
    }
}
public class ProductCountSpec : BaseSpecification<Product>
{
    public ProductCountSpec(GetAllProductQuery specParams): base(Expression.ExpressionSpec(specParams))
    {
        IsPaginationEnabled = false;
    }
}
public static class Expression
{
    public static Expression<Func<Product, bool>> ExpressionSpec(GetAllProductQuery specParams)
    {
        return x =>
    (string.IsNullOrEmpty(specParams.Search) || x.Title.ToLower().Contains(specParams.Search))
    &&
    (!specParams.BrandId.HasValue || x.ProductBrandId == specParams.BrandId)
    && (!specParams.TypeId.HasValue || x.ProductTypeId == specParams.TypeId);
    }

}