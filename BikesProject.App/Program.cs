using BikesProject.App;

if (args.Length < 1 || args.Length > 2)
{
    Console.WriteLine("USAGE: dotnet run -- <dirToScan> (<pathToWeather>)");
    return;
}
string pathToWeather;
if (args.Length == 1)
{
    pathToWeather = "weather21_03_to_26_09.csv";
}
else
{
    pathToWeather = args[1];
}

var configuratorData = Configurer.GetConfiguration();
List<string> filesList;
try
{
    filesList = DirectoryScanner.GetRidesData(args[0]);
}
catch (Exception e) when (e is DirectoryNotFoundException || e is FileNotFoundException)
{
    Console.WriteLine($"WRONG DIRECTORY {e.Message}");
    return;
}

for (int i = 0; i < filesList.Count; i++)
{
    string unzippedFile;
    try
    {
        unzippedFile = ZipLoader.LoadZip(filesList[i]);
    }
    catch (Exception e) when (e is FileNotFoundException)
    {
        Console.WriteLine(e.Message);
        return;
    }
    var fileLoader = new FileLoader(unzippedFile, pathToWeather, configuratorData);
    var data = fileLoader.GetData();
    if (data == null)
    {
        Console.WriteLine($"NO DATA IN {unzippedFile}");
        File.Delete(unzippedFile);
        continue;
    }
    
    Console.WriteLine(new string('#', 70));
    Console.WriteLine($"{i + 1}/{filesList.Count} file: {Path.GetFileNameWithoutExtension(unzippedFile)}");
    Console.WriteLine($"Rides loaded: {data.Rides.Count}");
    Console.WriteLine($"Stations loaded: {data.Stations.Count}");
    Console.WriteLine($"Weather days loaded: {data.Weather.Count}");

    Console.WriteLine(new string('=', 70));
    Console.WriteLine("GetStationsWithMaxAndMinBalance");
    var(maxStation, minStation) = Queries.GetStationsWithMaxAndMinBalance(data);
    Console.WriteLine($"Station with maximum balance: {maxStation.Item1}, {maxStation.Item2}");
    Console.WriteLine($"Station with minimum balance: {minStation.Item1}, {minStation.Item2}");

    Console.WriteLine(new string('=', 70));
    Console.WriteLine("GetNumberOfRidesByWeather");
    foreach (var tuple in Queries.GetNumberOfRidesByWeather(data))
    {
        Console.WriteLine($"{tuple.Item1.ToString(),25}: {tuple.Item2}");
    }

    Console.WriteLine(new string('=', 70));
    Console.WriteLine("GetMeanDisplacementDependingOnWeather");
    foreach (var tuple in Queries.GetMeanDisplacementDependingOnWeather(data))
    {
        Console.WriteLine($"{tuple.Item1.ToString(),25}: {tuple.Item2:0.00}km");
    }

    Console.WriteLine(new string('=', 70));
    Console.WriteLine("GetNumberOfRidesOnDayAndAtNight");
    var(dayRides, nightRides)=Queries.GetNumberOfRidesOnDayAndAtNight(data);
    Console.WriteLine($"There was {dayRides} day rides and {nightRides} night rides");

    Console.WriteLine(new string('=', 70));
    Console.WriteLine("GetMeanRidesDurationOfElectricalAndClassicBikesDependingOnTemperature");
    foreach (var tuple in Queries.GetMeanRidesDurationOfElectricalAndClassicBikesDependingOnTemperature(data))
    {
        Console.Write($"Temperature: {tuple.Item1,2},");
        if (configuratorData.ElectricalBikes)
        {
            Console.Write($"electric bikes: {tuple.Item2,-5:0.00}min ");
        }
        if (configuratorData.ClassicBikes)
        {
            Console.Write($"classic bikes: {tuple.Item3,-5:0.00}min");
        }
        Console.WriteLine();
    }
    File.Delete(unzippedFile);
}