using CrudSolidClean.Domain.RepositoryInterface;
using CrudSolidClean.Infrastructure.DatabaseContext;
using CrudSolidClean.Infrastructure.RepositoryImplementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrudSolidClean.Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(config.GetConnectionString("Default")));
            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }
    }
}
