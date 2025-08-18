namespace Climagora.Api.Models;
public class WeatherForecast
{
    public string Date { get; set; }
    public string FullDate { get; set; }
    public string Weekday { get; set; }
    public int Max { get; set; }
    public int Min { get; set; }
    public int Humidity { get; set; }
    public double? Cloudiness { get; set; }
    public double? Rain { get; set; }
    public int RainProbability { get; set; }
    public string WindSpeedy { get; set; }
    public string Sunrise { get; set; }
    public string Sunset { get; set; }
    public string MoonPhase { get; set; }
    public string Description { get; set; }
    public string Condition { get; set; }
}
