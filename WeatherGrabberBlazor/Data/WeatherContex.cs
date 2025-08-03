using Microsoft.EntityFrameworkCore;
using WeatherGrabber.Models;

namespace WeatherGrabber.Data;

public class WeatherContext : DbContext
{
    public DbSet<WeatherHistory> WeatherHistory { get; set; } = null!;

    public WeatherContext(DbContextOptions<WeatherContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WeatherHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.City, e.TimestampUtc }).IsUnique();
            entity.Property(e => e.City).IsRequired();
            entity.Property(e => e.Temperature).IsRequired();
            entity.Property(e => e.TimestampUtc).IsRequired();
        });
    }
}