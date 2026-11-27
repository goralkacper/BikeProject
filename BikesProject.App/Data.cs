namespace BikesProject.App;

public class Data(List<Ride> rides, List<Station> stations, List<WeatherData> weather)
{
    public List<Ride> Rides { get; } = rides;
    public List<Station> Stations { get; } = stations;
    public List<WeatherData> Weather { get; } = weather;
}

public record WeatherData(
    DateOnly Date,
    WeatherCode Weather,
    TimeOnly Sunrise,
    TimeOnly Sunset,
    float Temperature,
    float RainSum,
    float SnowSum);

public record Station(string Id, string Name, float Latitude, float Longitude);

public record Ride(
    string Id,
    BikeType Bike,
    DateTime Start,
    DateTime End,
    string StartStationId,
    string EndStationId,
    SubscriptionType Subscription);