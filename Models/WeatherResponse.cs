namespace Climagora.Api.Models;
public class WeatherResponse
{
    public string By { get; set; }
    public bool ValidKey { get; set; }
    public WeatherResults Results { get; set; }
    public int ExecutionTime { get; set; }
    public bool FromCache { get; set; }
}
