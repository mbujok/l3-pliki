public class DirectoryWatcher : IDisposable // Stage2.1
{
    private readonly string _path;
    private readonly FileSystemWatcher _fileWatcher;
    private readonly FileSystemWatcher _directoryWatcher;
    private readonly List<string> _files = new();
    private readonly List<string> _directories = new();
    public DirectoryWatcher(string path)
    {
        _path = path;
        _fileWatcher = new FileSystemWatcher(path);
        _fileWatcher.NotifyFilter = NotifyFilters.FileName;
        
        _directoryWatcher = new FileSystemWatcher(path);
        _directoryWatcher.NotifyFilter = NotifyFilters.DirectoryName;
        foreach (var file in Directory.GetFiles(path))
        {
            _files.Add(Path.GetFileName(file));
        }
        foreach (var directory in Directory.GetDirectories(path))
        {
            _directories.Add(Path.GetFileName(directory));
        }
        _fileWatcher.Created += OnFileCreated;
        _fileWatcher.Deleted += OnFileDeleted;
        _fileWatcher.Renamed += OnFileRenamed;
        _directoryWatcher.Created += OnDirectoryCreated;
        _directoryWatcher.Deleted += OnDirectoryDeleted;
        _directoryWatcher.Renamed += OnDirectoryRenamed;
        _fileWatcher.EnableRaisingEvents = true;
        _directoryWatcher.EnableRaisingEvents = true;
    }
    public event EventHandler? DirectoryChanged;
    public string[] Files => _files.ToArray();
    public string[] Directories => _directories.ToArray();

    private void OnFileCreated(object sender, FileSystemEventArgs e)
    {
        _files.Add(e.Name!);
        DirectoryChanged?.Invoke(this, EventArgs.Empty);
    }
    
    private void OnFileDeleted(object sender, FileSystemEventArgs e)
    {
        _files.Remove(e.Name!);
        DirectoryChanged?.Invoke(this, EventArgs.Empty);
    }
    
    private void OnFileRenamed(object sender, RenamedEventArgs e)
    {
        _files.Remove(e.OldName!);
        _files.Add(e.Name!);
        DirectoryChanged?.Invoke(this, EventArgs.Empty);
    }
    
    private void OnDirectoryCreated(object sender, FileSystemEventArgs e)
    {
        _directories.Add(e.Name!);
        DirectoryChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnDirectoryDeleted(object sender, FileSystemEventArgs e)
    {
        _directories.Remove(e.Name!);
        DirectoryChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnDirectoryRenamed(object sender, RenamedEventArgs e)
    {
        _directories.Remove(e.OldName!);
        _directories.Add(e.Name!);
        DirectoryChanged?.Invoke(this, EventArgs.Empty);
    }
    public void Dispose()
    {
        _fileWatcher.Created -= OnFileCreated;
        _fileWatcher.Deleted -= OnFileDeleted;
        _fileWatcher.Renamed -= OnFileRenamed;
        _directoryWatcher.Created -= OnDirectoryCreated;
        _directoryWatcher.Deleted -= OnDirectoryDeleted;
        _directoryWatcher.Renamed -= OnDirectoryRenamed;
        _fileWatcher.Dispose();
        _directoryWatcher.Dispose();
    }
}
