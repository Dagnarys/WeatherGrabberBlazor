namespace WeatherGrabber.Models;

public class WeatherHistory
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public DateTime TimestampUtc { get; set; }
}