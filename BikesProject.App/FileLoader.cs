using System.Globalization;

namespace BikesProject.App;

public class FileLoader(string dataPath, string weatherPath, ConfigurerData configuration)
{
    readonly ConfigurerData _configuration = configuration;
    readonly string _dataPath = dataPath;
    readonly string _weatherPath = weatherPath;

    public Data? GetData()
    {
        var (rides, stations, skip) = GetRidesAndStations();
        if (skip)
        {
            return null;
        }
        var weather = GetWeather(rides);
        return new Data(rides, stations, weather);
    }

    (List<Ride>, List<Station>, bool) GetRidesAndStations()
    {
        var rides = new List<Ride>();
        var stations = new List<Station>();

        using var file = File.OpenRead(_dataPath);
        using var reader = new StreamReader(file);

        reader.ReadLine();
        while (reader.ReadLine() is { } line)
        {
            var lineElements = line.Split(',');
            if (lineElements.Length != 13)
            {
                continue;
            }

            var id = lineElements[0];
            var bike = lineElements[1].Trim("\"").CompareTo("classic_bike", StringComparison.OrdinalIgnoreCase) == 0
                ? BikeType.ClassicBike
                : BikeType.ElectricBike;
            if (!_configuration.CheckBike(bike))
            {
                continue;
            }
            if (!DateTime.TryParse(lineElements[2].Trim("\""), CultureInfo.InvariantCulture, out var start))
            {
                continue;
            }
            if (!_configuration.CheckData(DateOnly.FromDateTime(start)))
            {
                continue;
            }
            if (!DateTime.TryParse(lineElements[3].Trim("\""), CultureInfo.InvariantCulture, out var end))
            {
                continue;
            }
            if (!_configuration.CheckData(DateOnly.FromDateTime(end)))
            {
                continue;
            }
            var startStationId = lineElements[5].Trim("\"").ToString();
            if (!stations.Any(s => s.Id == startStationId))
            {
                var startStationName = lineElements[4].Trim("\"").ToString();
                if (!float.TryParse(lineElements[8].Trim("\""), CultureInfo.InvariantCulture, out var startLatitude))
                {
                    continue;
                }
                if (!float.TryParse(lineElements[9].Trim("\""), CultureInfo.InvariantCulture, out var startLongitude))
                {
                    continue;
                }
                stations.Add(new Station(startStationId, startStationName, startLatitude, startLongitude));
            }
            var endStationId = lineElements[7].Trim("\"").ToString();
            if (!stations.Any(s => s.Id == endStationId))
            {
                var endStationName = lineElements[6].Trim("\"").ToString();
                if (!float.TryParse(lineElements[10].Trim("\""), CultureInfo.InvariantCulture, out var endLatitude))
                {
                    continue;
                }
                if (!float.TryParse(lineElements[11].Trim("\""), CultureInfo.InvariantCulture, out var endLongitude))
                {
                    continue;
                }
                stations.Add(new Station(endStationId, endStationName, endLatitude, endLongitude));
            }
            var subscription =
                lineElements[12].Trim("\"").CompareTo("member", StringComparison.OrdinalIgnoreCase) == 0
                    ? SubscriptionType.Member
                    : SubscriptionType.Casual;
            if (!_configuration.CheckSubscription(subscription))
            {
                continue;
            }

            rides.Add(new Ride(id, bike, start, end, startStationId, endStationId, subscription));
        }
        var skip = false;
        if (rides.Count == 0)
        {
            skip = true;
        }
        return (rides, stations, skip);
    }

    List<WeatherData> GetWeather(List<Ride>? rides = null)
    {
        var haveData = true;
        var earliestData = new DateOnly();
        var latestData = new DateOnly();
        if (rides == null)
        {
            haveData = false;
        }
        else
        {
            earliestData = DateOnly.FromDateTime(rides.Min(r => r.Start));
            latestData = DateOnly.FromDateTime(rides.Max(r => r.End));
        }

        var weather = new List<WeatherData>();

        using var file = File.OpenRead(_weatherPath);
        using var reader = new StreamReader(file);

        reader.ReadLine();
        while (reader.ReadLine() is { } line)
        {
            var lineElements = line.Split(',');
            if (lineElements.Length != 7)
            {
                continue;
            }

            if (!DateOnly.TryParse(lineElements[0], CultureInfo.InvariantCulture, out var date))
            {
                continue;
            }
            if (haveData && date > latestData)
            {
                break;
            }
            if (haveData && date < earliestData)
            {
                continue;
            }
            if (!int.TryParse(lineElements[1], out var weatherCodeInt))
            {
                continue;
            }
            var weatherCode = (WeatherCode)weatherCodeInt;
            if (!DateTime.TryParse(lineElements[2], CultureInfo.InvariantCulture, out var sunriseWithDateGtm0))
            {
                continue;
            }
            var sunriseWithDateGtmNy = sunriseWithDateGtm0.AddHours(-5);
            var sunrise = TimeOnly.FromDateTime(sunriseWithDateGtmNy);
            if (!DateTime.TryParse(lineElements[3], CultureInfo.InvariantCulture, out var sunsetWithDateGtm0))
            {
                continue;
            }
            var sunsetWithDateGtmNy = sunsetWithDateGtm0.AddHours(-5);
            var sunset = TimeOnly.FromDateTime(sunsetWithDateGtmNy);
            if (!float.TryParse(lineElements[4], CultureInfo.InvariantCulture, out var temperature))
            {
                continue;
            }
            if (!float.TryParse(lineElements[5], CultureInfo.InvariantCulture, out var rainSum))
            {
                continue;
            }
            if (!float.TryParse(lineElements[6], CultureInfo.InvariantCulture, out var snowSum))
            {
                continue;
            }

            weather.Add(new WeatherData(date, weatherCode, sunrise, sunset, temperature, rainSum, snowSum));
        }
        return weather;
    }
}