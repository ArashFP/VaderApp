using CsvHelper.Configuration;
using System.Globalization;

namespace VaderApp.UI
{
  // Mappning av CSV-kolumner till WeatherCsvRow-egenskaper
  // Denna klass används av CsvHelper för att korrekt tolka CSV-filen.
  public class WeatherCsvRowMap : ClassMap<WeatherCsvRow>
  {
    public WeatherCsvRowMap()
    {
      // Datum + tid
      Map(m => m.Datum)
          .Name("Datum")
          .TypeConverterOption.Format("yyyy-MM-dd H:mm");

      // Plats: "Ute" / "Inne"
      Map(m => m.Plats)
          .Name("Plats");

      // Temperatur (med punkt som decimal)
      Map(m => m.Temp)
          .Name("Temp")
          .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);

      // Luftfuktighet
      Map(m => m.Luftfuktighet)
          .Name("Luftfuktighet")
          .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);
    }
  }
}
