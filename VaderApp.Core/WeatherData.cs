namespace VaderApp.Core
{
  public class WeatherData
  {
    public int Id { get; set; }

    public DateTime Datum { get; set; }
    public string Plats { get; set; } = string.Empty;
    public double Temperatur { get; set; }
    public int Luftfuktighet { get; set; }

  }
}
