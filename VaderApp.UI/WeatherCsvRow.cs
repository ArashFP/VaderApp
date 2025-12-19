namespace VaderApp.UI
{
  // Representerar en rad i CSV-filen för väderdata, alltså Datum, Plats, Temp och Luftfuktighet. 
  // Denna klass används för att tolka CSV-filen innan datan sparas i databasen.
  public class WeatherCsvRow
  {
    public DateTime Datum { get; set; }
    public string Plats { get; set; } = string.Empty;
    public string Temp { get; set; } = string.Empty;
    public string Luftfuktighet { get; set; } = string.Empty;
  }
}
