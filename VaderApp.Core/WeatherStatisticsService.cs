//Linq ser ut att inte användas eftersom det är grått men .Where .Select .GroupBy .Orderby .Average används i koden nedan, detta är LINQ metoder så IDE:t har felaktigt markerat det som oanvänt
using System.Linq;


namespace VaderApp.Core
{
  public class WeatherStatisticsService
  {
    // Beräknar medeltemperaturen utomhus för en specifik dag.
    public double? GetOutdoorAverageTemperatureFilteredByDate(IEnumerable<WeatherData> data, DateTime date)
    {
      var result = data
          .Where(d =>
              d.Datum.Date == date.Date &&
              d.Plats == "Ute")
          .Select(d => d.Temperatur);

      if (!result.Any())
        return null;

      return result.Average();
    }
    // Beräknar medeltemperaturen utomhus per dag och sorterar resultaten i fallande ordning.
    public IEnumerable<(DateTime Date, double AverageTemperature)>
    GetOutdoorDailyAverageTemperaturesDescending(IEnumerable<WeatherData> data)
    {
      return data
          .Where(d => d.Plats == "Ute")
          .GroupBy(d => d.Datum.Date)
          .Select(g => (
              Date: g.Key,
              AverageTemperature: g.Average(x => x.Temperatur)
          ))
          .OrderByDescending(x => x.AverageTemperature);
    }
    // Beräknar medelvärdet av luftfuktigheten utomhus per dag och sorterar resultaten i stigande ordning.
    public IEnumerable<(DateTime Date, double AverageHumidity)>
      GetOutdoorDailyAverageHumidityAscending(IEnumerable<WeatherData> data)
    {
      return data
        .Where(d => d.Plats == "Ute")
        .GroupBy(d => d.Datum.Date)
        .Select(g => (
            Date: g.Key,
            AverageHumidity: g.Average(x => x.Luftfuktighet)
        ))
        .OrderBy(x => x.AverageHumidity);
    }
    // Beräknar mögelrisken utomhus per dag och sorterar resultaten i stigande ordning.
    public IEnumerable<(DateTime Date, double MoldRisk)>
    GetOutdoorDailyMoldRiskAscending(IEnumerable<WeatherData> data)
    {
      return data
          .Where(d => d.Plats == "Ute")
          .GroupBy(d => d.Datum.Date)
          .Select(g => (
              Date: g.Key,
              MoldRisk: g.Average(x => x.Temperatur * x.Luftfuktighet)
          ))
          .OrderBy(x => x.MoldRisk);
    }

    // Beräknar det meteorologiska höstdatumet baserat på när medeltemperaturen utomhus är under 10°C i fem på varandra följande dagar efter den 31 juli.
    public DateTime? GetMeteorologicalAutumnDate(IEnumerable<WeatherData> data)
    {
      var dailyAverages = data
          .Where(d => d.Plats == "Ute")
          .GroupBy(d => d.Datum.Date)
          .Select(g => new
          {
            Date = g.Key,
            AvgTemp = g.Average(x => x.Temperatur)
          })
          .Where(d => d.Date.Month >= 8) // efter 31 juli
          .OrderBy(d => d.Date)
          .ToList();

      for (int i = 0; i <= dailyAverages.Count - 5; i++)
      {
        var fiveDays = dailyAverages.Skip(i).Take(5);

        if (fiveDays.All(d => d.AvgTemp < 10))
        {
          return dailyAverages[i].Date;
        }
      }
      return null;
    }

    // Beräknar det meteorologiska vinterdatumet baserat på när medeltemperaturen utomhus är under eller lika med 0°C i fem på varandra följande dagar.
    public DateTime? GetMeteorologicalWinterDate(IEnumerable<WeatherData> data)
    {
      var dailyAverages = data
          .Where(d => d.Plats == "Ute")
          .GroupBy(d => d.Datum.Date)
          .Select(g => new
          {
            Date = g.Key,
            AvgTemp = g.Average(x => x.Temperatur)
          })
          .OrderBy(d => d.Date)
          .ToList();

      for (int i = 0; i <= dailyAverages.Count - 5; i++)
      {
        var fiveDays = dailyAverages.Skip(i).Take(5);

        if (fiveDays.All(d => d.AvgTemp <= 0))
        {
          return dailyAverages[i].Date;
        }
      }

      return null;
    }
    // Beräknar medeltemperaturen inomhus för en specifik dag.
    public double? GetIndoorAverageTemperatureFilteredByDate(IEnumerable<WeatherData> data, DateTime date)
    {
      var result = data
          .Where(d =>
              d.Datum.Date == date.Date &&
              d.Plats == "Inne")
          .Select(d => d.Temperatur);

      if (!result.Any())
        return null;

      return result.Average();
    }

    public IEnumerable<DailyTemperatureResult>
    GetIndoorDailyAverageTemperaturesDescending(
        IEnumerable<WeatherData> data)
    {
      return data
          .Where(d => d.Plats == "Inne")
          .GroupBy(d => d.Datum.Date)
          .Select(g => new DailyTemperatureResult
          {
            Date = g.Key,
            AverageTemperature = g.Average(x => x.Temperatur)
          })
          .OrderByDescending(x => x.AverageTemperature);
    }

    public IEnumerable<DailyHumidityResult>
    GetIndoorDailyAverageHumidityAscending(
        IEnumerable<WeatherData> data)
    {
      return data
          .Where(d => d.Plats == "Inne")
          .GroupBy(d => d.Datum.Date)
          .Select(g => new DailyHumidityResult
          {
            Date = g.Key,
            AverageHumidity = (int)g.Average(x => x.Luftfuktighet)
          })
          .OrderBy(x => x.AverageHumidity);
    }

    public IEnumerable<MoldRiskResult>
    GetIndoorDailyMoldRiskAscending(
        IEnumerable<WeatherData> data)
    {
      return data
          .Where(d => d.Plats == "Inne")
          .GroupBy(d => d.Datum.Date)
          .Select(g => new MoldRiskResult
          {
            Date = g.Key,
            MoldRisk =
                  g.Average(x => x.Temperatur) *
                  g.Average(x => x.Luftfuktighet)
          })
          .OrderBy(x => x.MoldRisk);
    }



  }
}

