using Application.Contracts;
using Application.Dtos.DtoForProducts;
using Domain.Entities.ProductEntities;
using Domain.Exceptions;
using Mapster;
using MapsterMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ProductFeatures.Queries.GetSingleProduct
{
    public class GetProductQuery : IRequest<ProductDto>
    {
        public int Id { get; set; }
        public GetProductQuery(int id)
        {
            Id = id;
        }
    }
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDto>
    {
        private readonly IUnitOfWork _uow;

        public GetProductQueryHandler(IUnitOfWork uow )
        {
            _uow = uow;
        }
        public async Task<ProductDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var spec = new GetProductSpec(request.Id);
            var result = await _uow.Repository<Product>().GetEntityWithSpec(spec, cancellationToken);
            if (result == null) throw new NotFoundException();
            return result.Adapt<ProductDto>();
        }
    }
}
