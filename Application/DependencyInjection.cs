using Application.Interfaces_contracts_;
using Application.Mappers;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register Services
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();

            // Register Mappers
            services.AddScoped<IProductMapper, ProductMapper>();
            services.AddScoped<ICategoryMapper, CategoryMapper>();

            return services;
        }
    }
}
