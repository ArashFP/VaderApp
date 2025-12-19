using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Globalization; 
using VaderApp.DataAccess;
using VaderApp.UI;
using VaderApp.Core;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
      var connectionString = context.Configuration.GetConnectionString("DefaultConnection");

      services.AddDbContext<WeatherDbContext>(options => options.UseSqlServer(connectionString));
    }).Build();

// Skapa databasen automatiskt om den inte finns
using (var scope = host.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();
  db.Database.EnsureCreated();
}

Console.WriteLine("Databasen är redo.");

// Läs CSV
var csvReader = new CsvWeatherReader(host.Services.GetRequiredService<IConfiguration>());
var rows = csvReader.ReadAll();

Console.WriteLine($"Antal rader i CSV: {rows.Count}");

// Spara CSV-data i databasen
using (var scope = host.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();

  if (!db.WeatherData.Any()) // undvik dubbelimport
  {
    Console.WriteLine("Importerar data till databasen...");

    var entities = new List<WeatherData>();

    foreach (var row in rows)
    {
      if (!double.TryParse(row.Temp,NumberStyles.Any,CultureInfo.InvariantCulture,out var temp))
      {
        continue;
      }

      if (!int.TryParse(row.Luftfuktighet, out var humidity))
      {
        continue;
      }

      var entity = new WeatherData
      {
        Datum = row.Datum,
        Plats = row.Plats,
        Temperatur = temp,
        Luftfuktighet = humidity
      };

      entities.Add(entity);
    }

    db.WeatherData.AddRange(entities);
    db.SaveChanges();

    Console.WriteLine($"Importerade {entities.Count} rader till databasen.");
  }
  else
  {
    Console.WriteLine("Databasen innehåller redan data. Import hoppas över.");
  }
}

//Medeltemperatur med "dag" som filtrering
using (var scope = host.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();
  var allWeatherData = db.WeatherData.ToList();
  var statisticsService = new WeatherStatisticsService();
  var selectedDate = new DateTime(2016, month: 11, 30);
  var avgOutdoorTemp = statisticsService.GetOutdoorAverageTemperatureFilteredByDate(allWeatherData,selectedDate);

  if (avgOutdoorTemp.HasValue)
  {
    Console.WriteLine(
        $"Medeltemperatur UTOMHUS {selectedDate:yyyy-MM-dd}: {avgOutdoorTemp}: °C");
  }
  else
  {
    Console.WriteLine(
        $"Ingen utomhusdata för {selectedDate:yyyy-MM-dd}");
  }
}

using (var scope = host.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();
  var allWeatherData = db.WeatherData.ToList();

  var statisticsService = new WeatherStatisticsService();

  //Medeltemperatur valt datum (Utomhus)
  var selectedDate = new DateTime(2016, 10, 1);

  var avgOutdoorTemp =
      statisticsService.GetOutdoorAverageTemperatureFilteredByDate(
          allWeatherData, selectedDate);

  if (avgOutdoorTemp.HasValue)
  {
    Console.WriteLine(
        $"Medeltemperatur UTOMHUS {selectedDate:yyyy-MM-dd}: {avgOutdoorTemp:F1} °C");
  }
  else
  {
    Console.WriteLine($"Ingen utomhusdata för {selectedDate:yyyy-MM-dd}");
  }

  //Varmaste → kallaste dag (Utomhus)
  Console.WriteLine("\nVarmaste till kallaste dagar (utomhus):");

  var hottestDays =
      statisticsService.GetOutdoorDailyAverageTemperaturesDescending(allWeatherData);

  foreach (var day in hottestDays.Take(10))
  {
    Console.WriteLine(
        $"{day.Date:yyyy-MM-dd} → {day.AverageTemperature:F1} °C");
  }

  //Torraste → fuktigaste dag (Utomhus)
  Console.WriteLine("\nTorraste till fuktigaste dagar (utomhus):");

  var humidityDays =
      statisticsService.GetOutdoorDailyAverageHumidityAscending(allWeatherData);

  foreach (var day in humidityDays.Take(10))
  {
    Console.WriteLine(
        $"{day.Date:yyyy-MM-dd} → {day.AverageHumidity} %");
  }


  //Minst → störst mögelrisk (Utomhus)
  Console.WriteLine("\nMinst till störst mögelrisk (utomhus):");

  var moldRiskDays =
      statisticsService.GetOutdoorDailyMoldRiskAscending(allWeatherData);

  foreach (var day in moldRiskDays.Take(10))
  {
    Console.WriteLine(
        $"{day.Date:yyyy-MM-dd} → Mögelindex: {day.MoldRisk}");
  }

  //Meteorologisk höst
  var autumnDate =
      statisticsService.GetMeteorologicalAutumnDate(allWeatherData);

  if (autumnDate.HasValue)
  {
    Console.WriteLine(
        $"\nMeteorologisk höst inträffade: {autumnDate:yyyy-MM-dd}");
  }
  else
  {
    Console.WriteLine("\nIngen meteorologisk höst hittades.");
  }

  //Meteorologisk vinter
  var winterDate =
      statisticsService.GetMeteorologicalWinterDate(allWeatherData);

  if (winterDate.HasValue)
  {
    Console.WriteLine(
        $"Meteorologisk vinter inträffade: {winterDate:yyyy-MM-dd}");
  }
  else
  {
    Console.WriteLine("Ingen meteorologisk vinter hittades.");
  }

  // Medeltemperatur valt datum (Inomhus)
  var avgIndoorTemp =
      statisticsService.GetIndoorAverageTemperatureFilteredByDate(
          allWeatherData, selectedDate);

  if (avgIndoorTemp.HasValue)
  {
    Console.WriteLine(
        $"\nMedeltemperatur INOMHUS {selectedDate:yyyy-MM-dd}: {avgIndoorTemp:F1} °C");
  }
  else
  {
    Console.WriteLine(
        $"\nIngen inomhusdata för {selectedDate:yyyy-MM-dd}");
  }


  // Varmaste → kallaste dagar (Inomhus)
  Console.WriteLine("\nVarmaste till kallaste dagar (inomhus):");

  var indoorTempDays =
      statisticsService.GetIndoorDailyAverageTemperaturesDescending(allWeatherData);

  foreach (var day in indoorTempDays.Take(10))
  {
    Console.WriteLine(
        $"{day.Date:yyyy-MM-dd} → {day.AverageTemperature:F1} °C");
  }


  // Torraste → fuktigaste dagar (Inomhus)
  Console.WriteLine("\nTorraste till fuktigaste dagar (inomhus):");

  var indoorHumidityDays =
      statisticsService.GetIndoorDailyAverageHumidityAscending(allWeatherData);

  foreach (var day in indoorHumidityDays.Take(10))
  {
    Console.WriteLine(
        $"{day.Date:yyyy-MM-dd} → {day.AverageHumidity} %");
  }


  // Minst → störst mögelrisk (Inomhus)
  Console.WriteLine("\nMinst till störst mögelrisk (inomhus):");

  var indoorMoldRiskDays =
      statisticsService.GetIndoorDailyMoldRiskAscending(allWeatherData);

  foreach (var day in indoorMoldRiskDays.Take(10))
  {
    Console.WriteLine(
        $"{day.Date:yyyy-MM-dd} → Mögelindex: {day.MoldRisk}");
  }

}


