using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using UrlShortner.Context;
using UrlShortner.Repositories;

namespace UrlShortner.Extensions
{
    public static class AddingDbContext
    {
        public static IServiceCollection AddDbSettings(this IServiceCollection services, ConfigurationManager config)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            });

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUrlMappingRepository,UrlMappingRepository>();

            return services;
        }
    }
}
