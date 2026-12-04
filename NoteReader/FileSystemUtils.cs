using System.IO.Compression;

public static class FileSystemUtils
{
    public static StreamWriter? Log { get; private set; }
    public static string PrepareDirectory(string path) // Stage1.1
    {
        if (Path.GetExtension(path) == ".zip")
        {
            string name = Path.GetFileNameWithoutExtension(path);
            string tempPath = Path.Combine(Path.GetTempPath(), name);
            Directory.CreateDirectory(tempPath);
            ZipFile.ExtractToDirectory(path,tempPath);
            return tempPath;
        }
        return path;
    }
    public static int CountFiles(string path, string suffix = "") // Stage1.2
    {
        var directoryInfo = new DirectoryInfo(path);
        var files = directoryInfo.GetFiles();
        int counter = 0;
        foreach (var file in files)
        {
            if(file.Name.EndsWith(suffix))
                counter++;
        }
        return counter;
    }
    public static void WatchDirectory(string path) // Stage2.2
    {
        using var dir_watcher = new DirectoryWatcher(path);
        dir_watcher.DirectoryChanged += (sender, e) =>
        {
            foreach (var dir in dir_watcher.Directories)
                Console.WriteLine($"d: {dir}");
            foreach (var file in dir_watcher.Files)
                Console.WriteLine($"f: {file}");
        };
            

        Log = new StreamWriter(Path.Combine(path, $"{DateTime.Now.ToString("yyyy_MM_dd hh_mm_ss")}.log"));
        AppDomain.CurrentDomain.ProcessExit += (s, e) =>
        {
            Log?.WriteLine($"{DateTime.Now}: Application exit.");
            Log?.Dispose();
            Log = null;
        };
        Console.ReadLine();
    }
    public class FileSystemException(string? message) : Exception(message) { }
    
}
