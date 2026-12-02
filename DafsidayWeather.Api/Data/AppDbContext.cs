using DafsidayWeather.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DafsidayWeather.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Location> Locations => Set<Location>();
        public DbSet<WeatherReading> WeatherReadings => Set<WeatherReading>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Location>(entity =>
            {
                entity.Property(l => l.Id).HasMaxLength(100).IsRequired();
                entity.Property(l => l.Name).HasMaxLength(100).IsRequired();
                entity.Property(l => l.Country).HasMaxLength(100).IsRequired();

                entity.HasIndex(l => new { l.Name, l.Country }).IsUnique();
            });

            modelBuilder.Entity<WeatherReading>(entity =>
            {
                entity.Property(w => w.Id).ValueGeneratedNever();
                entity.Property(w => w.Condition).HasMaxLength(50).IsRequired();

                entity.Ignore(w => w.TemperatureF);

                entity.HasOne(w => w.Location)
                      .WithMany(l => l.WeatherReadings)
                      .HasForeignKey(w => w.LocationId)
                      .OnDelete(DeleteBehavior.Cascade);

                // mempercepat pencarian data cuaca terbaru di lokasi X
                entity.HasIndex(w => new { w.LocationId, w.ObservedAt });
            });
        }
    }
}
