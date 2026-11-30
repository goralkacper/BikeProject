using System.IO.Compression;

namespace BikesProject.App;

public static class ZipLoader
{
    public static string LoadZip(string zipPath)
    {
        using var archive = ZipFile.OpenRead(zipPath);
        var destination = Path.Combine(Directory.GetCurrentDirectory(), Path.GetFileNameWithoutExtension(zipPath));
        foreach (var file in archive.Entries)
        {
            if (file.FullName.Contains("MACOSX"))
            {
                continue;
            }
            if (file.Name.EndsWith(".csv"))
            {
                file.ExtractToFile(destination, true);
                return destination;
            }
        }
        throw new FileNotFoundException("FILE .csv NOT FOUND");
    }
}