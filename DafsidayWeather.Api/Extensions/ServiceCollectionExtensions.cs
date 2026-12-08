using System.Threading.RateLimiting;
using DafsidayWeather.Api.Configuration;
using DafsidayWeather.Api.Services;
using DafsidayWeather.Api.Services.Interfaces;

namespace DafsidayWeather.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWeatherServices(this IServiceCollection services, IConfiguration configuration)
        {
            var section = configuration.GetSection(OpenMeteoSettings.SectionName);
            var settings = section.Get<OpenMeteoSettings>() ?? new OpenMeteoSettings();

            services.Configure<OpenMeteoSettings>(section);

            // Batas jumlah entri cache, supaya memori tidak bisa dipenuhi lewat banyak request unik
            services.AddMemoryCache(options => options.SizeLimit = 1000);

            services.AddHttpClient<IWeatherService, WeatherService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("DafsidayWeather/1.0");
            });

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
