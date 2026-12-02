using System.Threading.RateLimiting;
using DafsidayWeather.Api.Configuration;
using DafsidayWeather.Api.Data;
using DafsidayWeather.Api.Repositories;
using DafsidayWeather.Api.Repositories.Interfaces;
using DafsidayWeather.Api.Services;
using DafsidayWeather.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DafsidayWeather.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IWeatherReadingRepository, WeatherReadingRepository>();

            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IWeatherReadingService, WeatherReadingService>();

            return services;
        }

        public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
        {
            var settings = configuration.GetSection(RateLimitSettings.SectionName).Get<RateLimitSettings>()
                ?? new RateLimitSettings();

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                // Batas per alamat IP
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = settings.PermitLimit,
                        Window = TimeSpan.FromSeconds(settings.WindowSeconds),
                        QueueLimit = 0
                    });
                });
            });

            return services;
        }
    }
}