using InventoryBLL.Interface;
using InventoryBLL;
using InventoryDAL;
using InventoryDAL.Data;
using InventoryDAL.Interface;
using LoggerService.Interface;
using LoggerService;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Extensions
{
    public static class ApplicationServiceExtension
    {

        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {

            services.AddDbContext<InventoryDbContext>(options =>
                  options.UseSqlServer(config.GetConnectionString("DefaultConnection"), b => b.MigrationsAssembly("InventoryDAL")));

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder => builder
                .WithOrigins("https://localhost:4200", "http://localhost:4200")
                .AllowCredentials()
                .AllowAnyMethod()
                .AllowAnyHeader());
            });

            services.AddSingleton<ILoggerManager, LoggerManager>();

            services.AddScoped<IProductBLL, ProductBLL>();
            services.AddScoped<IProductDAL, ProductDAL>();
            services.AddScoped<IAccountBLL, AccountBLL>();
            services.AddScoped<IAccountDAL, AccountDAL>();

            return services;
        }
    }
}
