using System;
using Application.Common.BehaviorPipes;
using Application.Common.Mapping;
using Application.Common.Mapping.Resolvers;
using Application.Common.Settings;
using Application.Contracts;
using Application.Dtos.DtoForProducts;
using Domain.Entities.ProductEntities;
using Mapster;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class ConfigureService
    {
        public static void AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var section = configuration.GetSection("AppSettings");
            var baseUrl = section[nameof(AppSettings.BaseUrl)];
            var imagesPath = section[nameof(AppSettings.ProductImagesPath)];

            if (string.IsNullOrWhiteSpace(baseUrl) ||
                string.IsNullOrWhiteSpace(imagesPath))
            {
                throw new InvalidOperationException(
                    "AppSettings:BaseUrl and AppSettings:ProductImagesPath are required.");
            }

            services.Configure<AppSettings>(section);

            var assembly = typeof(ConfigureService).Assembly;
            var config = TypeAdapterConfig.GlobalSettings;

            MappingProfile.ApplyMappingsFromAssembly(config, assembly);
            config.ForType<Product, ProductDto>()
                .Map(dest => dest.PictureUrl,src => ProductImageUrlResolver.Resolve(src.PictureUrl,baseUrl,imagesPath));

            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(assembly));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachedQueryBehavior<,>));
        }
    }
}
