namespace BikesProject.App;

public static class DirectoryScanner
{
    public static List<string> GetRidesData(string directoryPath)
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

        var chosenFiles = new List<string>();
        string? fileNumberText;
        int fileNumber;
        string? addMoreFilesText;
        bool addMoreFiles;
        do
        {
            do
            {
                Console.WriteLine("Choose file to analyze");
                foreach (var file in files)
                {
                    Console.WriteLine($"{file.Key} {file.Value}");
                }
                fileNumberText = Console.ReadLine();
            } while (!int.TryParse(fileNumberText, out fileNumber) || fileNumber < 0 || fileNumber >= files.Count);
            if (!chosenFiles.Contains(files[fileNumber]))
            {
                chosenFiles.Add(files[fileNumber]);
            }
            else
            {
                Console.WriteLine("You have already added this file");
            }
            if (chosenFiles.Count == files.Count)
            {
                break;
            }
            Console.WriteLine("Do you want to add more files?");
            addMoreFilesText = Console.ReadLine();
            addMoreFiles = ConvertToBool(addMoreFilesText);
        } while (addMoreFiles);
        return chosenFiles;
    }

    static bool ConvertToBool(string? text)
    {
        if (text == null)
        {
            return false;
        }
        if (text.CompareTo("yes", StringComparison.OrdinalIgnoreCase) == 0 ||
            text.CompareTo("y", StringComparison.OrdinalIgnoreCase) == 0 || text == "1")
        {
            return true;
        }
        return false;
    }
}