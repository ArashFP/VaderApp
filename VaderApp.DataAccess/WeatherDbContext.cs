using Microsoft.EntityFrameworkCore;
using VaderApp.Core;

namespace VaderApp.DataAccess
{
  public class WeatherDbContext : DbContext
  {
    public WeatherDbContext(DbContextOptions<WeatherDbContext> options)
        : base(options)
    {
    }

    public DbSet<WeatherData> WeatherData { get; set; }
  }
}
