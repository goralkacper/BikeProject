namespace BikesProject.App;

public static class DirectoryScanner
{
    public static string GetRidesData(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException();
        }

        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true
        };
        var files = Directory.GetFiles(directoryPath, "*.csv.zip", options).Index()
            .ToDictionary(t => t.Index, t => t.Item);
        if (files.Count == 0)
        {
            throw new FileNotFoundException();
        }

        string? fileNumberText;
        int fileNumber;
        do
        {
            Console.WriteLine("Choose file to analyze");
            foreach (var file in files)
            {
                Console.WriteLine($"{file.Key} {file.Value}");
            }
            fileNumberText = Console.ReadLine();
        } while (!int.TryParse(fileNumberText, out fileNumber) || fileNumber < 0 || fileNumber >= files.Count);
        return files[fileNumber];
    }
}