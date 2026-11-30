using Application.Common.Mapping;
using Application.Dtos.Common;
using Domain.Entities.ProductEntities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.DtoForProducts
{
    public class ProductDto : CommandDto , Application.Common.Mapping.IMapFrom<Product>
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        public int ProductTypeId { get; set; }
        public int ProductBrandId { get; set; }
        public string productType { get; set; } // title
        public string ProductBrand { get; set; } // title

        public void Mapping(TypeAdapterConfig config)
        {
            config.NewConfig<Product, ProductDto>()
                .Map(dest => dest.productType, src => src.productType.Title)
                .Map(dest => dest.ProductBrand, src => src.ProductBrand.Title);
        }

    }
}
