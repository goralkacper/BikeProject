namespace BikesProject.App;

// Codes from https://open-meteo.com/en/docs/historical-weather-api?csv_coordinates=New+York&latitude=40.7143&longitude=-74.006&start_date=2021-03-01&end_date=2026-10-01&hourly=&daily=weather_code,sunrise,sunset,temperature_2m_mean,rain_sum,snowfall_sum
public enum WeatherCode
{
    ClearSky = 0,
    MainlyClear = 1,
    PartlyCloud = 2,
    Overcast = 3,
    Fog = 45,
    DepositingRimeFog = 48,
    LightDrizzle = 51,
    ModerateDrizzle = 53,
    DenseDrizzle = 55,
    LightFreezingDrizzle = 56,
    DenseFreezingDrizzle = 57,
    SlightRain = 61,
    ModerateRain = 63,
    HeavyRain = 65,
    LightFreezingRain = 66,
    HeavyFreezingRain = 67,
    SlightSnowfall = 71,
    ModerateSnowfall = 73,
    HeavySnowfall = 75,
    SnowGrains = 77,
    SlightRainShowers = 80,
    ModerateRainShowers = 81,
    ViolentRainShowers = 82,
    SlightSnowShowers = 85,
    HeavySnowShowers = 86,
    Thunderstorm = 95,
    ThunderstormWithSlightHail = 96,
    HeavyThunderstorm = 97,
    ThunderstormWithHeavyHail = 99
}