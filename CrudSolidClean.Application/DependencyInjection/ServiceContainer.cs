using CrudSolidClean.Application.MappingImplementation;
using CrudSolidClean.Application.MappingInterface;
using CrudSolidClean.Application.UseCaseImplementation;
using CrudSolidClean.Application.UseCaseInterface;
using Microsoft.Extensions.DependencyInjection;

namespace CrudSolidClean.Application.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductMapper, ProductMapper>();
            return services;
        }
    }
}
