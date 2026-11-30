using Application.Contracts;
using Application.Dtos.DtoForProducts;
using Application.Wrappers;
using Domain.Entities.ProductEntities;
using Mapster;
using MapsterMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ProductFeatures.Queries.GetAllProducts
{
    public class GetAllProductQuery : RequestParameterBasic, IRequest<PaginationResponse<ProductDto>> , ICacheQuery
    {
        public int? TypeId { get; set; }
        public int? BrandId { get; set; }
        public int HoursSaveData => 1;
    }
    public class GetAllProductQueryHandler : IRequestHandler<GetAllProductQuery, PaginationResponse<ProductDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllProductQueryHandler(IUnitOfWork unitOfWork )
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<PaginationResponse<ProductDto>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            var spec = new GetProductSpec(request);
            var count = await _unitOfWork.Repository<Product>().CountAnySpec(new ProductCountSpec(request),cancellationToken);
            var result = await _unitOfWork.Repository<Product>().ListAsyncSpec(spec, cancellationToken);
            var model = result.Adapt<IEnumerable<ProductDto>>();
            return new PaginationResponse<ProductDto>(request.PageIndex,request.PageSize,count , model);
        }
    }
}
