namespace BikesProject.App;

public static class Queries
{
    public static ((string, int), (string, int)) GetStationsWithMaxAndMinBalance(Data data)
    {
        var startStations = data.Rides
            .GroupBy(r => r.StartStationId)
            .Select(g => (g.Key, Count: g.Count()))
            .ToList();
        var endStations = data.Rides
            .GroupBy(r => r.EndStationId)
            .Select(g => (g.Key, Count: g.Count()))
            .ToList();
        var balanceStations = data.Stations
            .Select(station =>
            {
                var startBikes = startStations.FirstOrDefault(s => s.Key == station.Id).Count;
                var endBikes = endStations.FirstOrDefault(s => s.Key == station.Id).Count;
                return (Station: station.Name, Balance: endBikes - startBikes);
            })
            .OrderByDescending(t => t.Balance)
            .ToList();
        return (balanceStations.First(), balanceStations.Last());
    }

    public static IEnumerable<(WeatherCode, int)> GetNumberOfRidesByWeather(Data data)
    {
        return data.Weather
            .GroupJoin(data.Rides,
                w => w.Date,
                r => DateOnly.FromDateTime(r.Start),
                (w, rs) => (w.Weather, Rides: rs.Count()))
            .GroupBy(t => t.Weather)
            .Select(g => (g.Key, g.Sum(t => t.Rides)))
            .Where(t => t.Item2 != 0);
    }

    public static IEnumerable<(WeatherCode, float)> GetMeanDisplacementDependingOnWeather(Data data)
    {
        return data.Rides
            .Join(data.Stations,
                r => r.StartStationId,
                s => s.Id,
                (r, s) => (Ride: r, StartStation: s))
            .Join(data.Stations,
                t => t.Ride.EndStationId,
                s => s.Id,
                (t, s) => (t.Ride, t.StartStation, EndStation: s))
            .Select(t => (t.Ride,
                Displacement: MathF.Sqrt(MathF.Pow((t.StartStation.Latitude - t.EndStation.Latitude) * 111.1f, 2) +
                                         MathF.Pow(
                                             (t.StartStation.Longitude - t.EndStation.Longitude) * 111.3f *
                                             MathF.Cos((t.StartStation.Latitude + t.EndStation.Latitude) / 2f *
                                                 MathF.PI / 180f), 2))))
            .Join(data.Weather,
                t => DateOnly.FromDateTime(t.Ride.Start),
                w => w.Date,
                (t, w) => (w.Weather, t.Displacement))
            .GroupBy(t => t.Weather)
            .Select(g => (g.Key, g.Average(t => t.Displacement)));
    }

    public static (int, int) GetNumberOfRidesOnDayAndAtNight(Data data)
    {
        return data.Rides
            .GroupBy(r => (Date: DateOnly.FromDateTime(r.Start), r.Start.Hour, r.Start.Minute))
            .Join(data.Weather,
                g => g.Key.Date,
                w => w.Date,
                (g, w) => (Time: new TimeOnly(g.Key.Hour, g.Key.Minute), w.Sunrise, w.Sunset, Rides: g.Count()))
            .Aggregate((0, 0), (cur, t) =>
            {
                if (t.Time < t.Sunset && t.Time >= t.Sunrise)
                {
                    cur.Item1 += t.Rides;
                    return cur;
                }
                cur.Item2 += t.Rides;
                return cur;
            });
    }

    public static IEnumerable<(int, double, double)>
        GetMeanRidesDurationOfElectricalAndClassicBikesDependingOnTemperature(Data data)
    {
        return data.Rides
            .Join(data.Weather,
                r => DateOnly.FromDateTime(r.Start),
                w => w.Date,
                (r, w) => (Ride: r, w.Temperature))
            .GroupBy(t => (int)MathF.Round(t.Temperature))
            .Select(g => (g.Key,
                g.Where(r => r.Ride.Bike == BikeType.ElectricBike)
                    .Select(r => (r.Ride.End - r.Ride.Start).TotalMinutes)
                    .DefaultIfEmpty()
                    .Average(),
                g.Where(r => r.Ride.Bike == BikeType.ClassicBike)
                    .Select(r => (r.Ride.End - r.Ride.Start).TotalMinutes)
                    .DefaultIfEmpty()
                    .Average()))
            .OrderBy(t => t.Key);
    }
}