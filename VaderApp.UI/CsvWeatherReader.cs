using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace VaderApp.UI
{
  public class CsvWeatherReader
  {
    private readonly string _filePath;

    public CsvWeatherReader(IConfiguration configuration)
    {
      _filePath = configuration["CsvSettings:FilePath"];
    }
    private string NormalizeNumber(string value)
    {
      return value?
        .Replace('−', '-') 
        .Trim();
    }

    public List<WeatherCsvRow> ReadAll()
    {
      using var reader = new StreamReader(_filePath);
      using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
      {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        BadDataFound = null
      });

      csv.Context.RegisterClassMap<WeatherCsvRowMap>();

      var rawRows = csv.GetRecords<WeatherCsvRow>().ToList();

      foreach (var row in rawRows)
      {
        row.Temp = NormalizeNumber(row.Temp);
        row.Luftfuktighet = NormalizeNumber(row.Luftfuktighet);
      }

      return rawRows;
    }
  }
}