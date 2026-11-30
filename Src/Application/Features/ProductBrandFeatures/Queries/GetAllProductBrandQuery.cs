using Application.Contracts;
using Domain.Entities.ProductEntities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ProductBrandFeatures.Queries
{
    public class GetAllProductBrandQuery : IRequest<IEnumerable<ProductBrand>>
    {
    }
    public class GetAllProductBrandQueryHandler : IRequestHandler<GetAllProductBrandQuery, IEnumerable<ProductBrand>>
    {
        private readonly IUnitOfWork _uow;
        public GetAllProductBrandQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public async Task<IEnumerable<ProductBrand>> Handle(GetAllProductBrandQuery request, CancellationToken cancellationToken)
        {
            return await _uow.Repository<ProductBrand>().GetAllAsync(cancellationToken);
        }
    }
}
