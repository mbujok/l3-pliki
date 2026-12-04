namespace Snapshot;
using System.Threading;

public class DebouncedWatcher : IDisposable
{
    public event EventHandler<FileSystemEventArgs>? ChangeDetected;
    public event EventHandler? ChangesSettled;
    private bool _disposed = false;
    private readonly Lock _lock = new();
    private readonly Timer _timer;
    private readonly FileSystemWatcher _watcher;
    private readonly TimeSpan _quietPeriod;
    private readonly Func<string, bool> _isIgnored;

    public DebouncedWatcher(string directory, TimeSpan quietPeriod, Func<string, bool> isIgnored)
    {
        _timer = new Timer(OnTimerElapsed, null, Timeout.Infinite, Timeout.Infinite);
        _quietPeriod = quietPeriod;
        _isIgnored = isIgnored;
        _watcher = new FileSystemWatcher(directory);
        _watcher.IncludeSubdirectories = true;
        _watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite |
                                NotifyFilters.Size;
        _watcher.Created += OnFileSystemChanged;
        _watcher.Changed += OnFileSystemChanged;
        _watcher.Deleted += OnFileSystemChanged;
        _watcher.Renamed += OnFileSystemChanged;
        _watcher.Error += OnError;
    }
    
    public void Start()
    {
        _watcher.EnableRaisingEvents = true;
    }

    private void OnFileSystemChanged(object sender, FileSystemEventArgs e)
    {
        if (e.Name == null)
            return;
        string path = e.Name.Replace(Path.DirectorySeparatorChar,'/');
        if(_isIgnored(path))
            return;
        ChangeDetected?.Invoke(this, e);
        _timer.Change(_quietPeriod, Timeout.InfiniteTimeSpan);
    }
    
    private void OnError(object? sender, ErrorEventArgs e)
    {
        _timer.Change(_quietPeriod, Timeout.InfiniteTimeSpan);
    }
    
    private void OnTimerElapsed(object? state)
    {
        lock (_lock)
        {
            if (!_disposed)
            {
                ChangesSettled?.Invoke(this, EventArgs.Empty);
            }
        }
    }
    
    public void Dispose()
    {
        lock (_lock)
        {
            if (_disposed)
                return;

            _disposed = true;
        } 
        _watcher.Dispose();
        _timer.Dispose();
    }
}