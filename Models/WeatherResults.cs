namespace Climagora.Api.Models;
public class WeatherResults
{
    public int Temp { get; set; }
    public string Date { get; set; }
    public string Time { get; set; }
    public string ConditionCode { get; set; }
    public string Description { get; set; }
    public string Currently { get; set; }
    public string Cid { get; set; }
    public string City { get; set; }
    public string ImgId { get; set; }
    public int Humidity { get; set; }
    public double? Cloudiness { get; set; }
    public double? Rain { get; set; }
    public string WindSpeedy { get; set; }
    public int WindDirection { get; set; }
    public string WindCardinal { get; set; }
    public string Sunrise { get; set; }
    public string Sunset { get; set; }
    public string MoonPhase { get; set; }
    public string ConditionSlug { get; set; }
    public string CityName { get; set; }
    public string Timezone { get; set; }
    public List<WeatherForecast> Forecast { get; set; }
    public string Cref { get; set; }
}


