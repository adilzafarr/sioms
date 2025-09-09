using Microsoft.Extensions.DependencyInjection;
using SIOMS.Data.Configuration;
using SIOMS.Data.Interfaces;
using SIOMS.Data.Repositories;
using SIOMS.Models;

namespace SIOMS.Data.Extensions
{
    /// <summary>
    /// Extension methods for configuring repository services
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds repository services to the dependency injection container
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddRepositoryServices(this IServiceCollection services)
        {
            // Register repository configurations
            services.AddSingleton<IRepositoryConfiguration<User>, UserRepositoryConfiguration>();
            services.AddSingleton<IRepositoryConfiguration<Product>, ProductRepositoryConfiguration>();
            services.AddSingleton<IRepositoryConfiguration<Warehouse>, WarehouseRepositoryConfiguration>();

            // Register repositories
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IWarehouseRepository, WarehouseRepository>();

            // Register base repositories for direct use if needed
            services.AddScoped<IBaseRepository<User>, AuthRepository>();
            services.AddScoped<IBaseRepository<Product>, ProductRepository>();
            services.AddScoped<IBaseRepository<Warehouse>, WarehouseRepository>();

            return services;
        }
    }
}