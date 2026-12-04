namespace Snapshot;
using System.IO;

public class Program
{
    private static readonly string[] IgnorePatterns = ["*.tmp", "*.bak", "bin", "obj", "cache"];
    
    public static void PrintUsage()
    {
        Console.WriteLine("Usage: dotnet run -- scan <source>");
    }
    public static int Scan(string source)
    {
        if (!Directory.Exists(source))
        {
            Console.Error.WriteLine($"Source directory does not exist: {source}");
            return 1;
        }
        var scanner = new DirectoryScanner(source,IgnorePatterns);
        var files = scanner.Scan().OrderBy(f => f.RelativePath,StringComparer.Ordinal).ToList();
        Console.WriteLine($"Scanning {source}");
        foreach (var file in files)
        {
            Console.WriteLine($"{file.Size.ToHumanSize(),10}  {file.RelativePath}");
        }
        var num_of_files = files.Count;
        var sum_of_sizes = files.Sum(f => f.Size).ToHumanSize();
        Console.WriteLine($"{num_of_files} files, {sum_of_sizes} in total");
        Console.WriteLine("Largest files:");
        var largest_files = files.OrderByDescending(f => f.Size).Take(3);
        foreach (var larg_file in largest_files)
        {
            Console.WriteLine($"{larg_file.Size.ToHumanSize(),10} {larg_file.RelativePath}");
        }
        return 0;
    }

    public static int Backup(string source, string repository, long? maxSizeKb = null)
    {
        if (!Directory.Exists(source))
        {
            Console.Error.WriteLine($"Source directory does not exist: {source}");
            return 1;
        }

        if (PathUtils.IsInside(repository, source))
        {
            Console.Error.WriteLine($"Repository is inside the directory");
            return 1;
        }
        var engine = new BackupEngine(source, repository, IgnorePatterns);
        using var reporter = new ConsoleReporter(engine);
        if (maxSizeKb != null)
        {
            engine.FileFound += (sender, e) =>
            {
                if (e.File.Size > maxSizeKb.Value * 1024)
                {
                    e.Cancel = true;
                    Console.WriteLine($"Skipping {e.File.RelativePath} " + $"({e.File.Size.ToHumanSize()} > {maxSizeKb.Value} KB)");
                }
            };
        }
        engine.Run();
        return 0;
    }
    
    public static int Main(string[] args)
    {
        try
        {
            switch (args)
            {
                case ["scan", var source]:
                    return Scan(source);
                case ["backup", var source, var repository]:
                    return Backup(source, repository);
                case ["backup", var source, var repository, var maxSize] when long.TryParse(maxSize, out long maxSizeKb):
                    return Backup(source, repository, maxSizeKb);
                default:
                    PrintUsage();
                    return 1;
            }
        }
        catch(Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
    }
}