// » selected directory
// - unselected directory
// ■ selected file
// · unselected file
using ConsolePainter;
internal class DirectorySource : IDataSource<string>, IDisposable//Stage3.1, Stage3.2
{
    public string Name { get; }
    private readonly DirectoryWatcher _watcher;
    public IEnumerable<string> Data
    {
        get
        {
            int i = 0;
            foreach (var directory in _watcher.Directories)
            {
                string marker = i == Select ? "»" : "-";
                int count = FileSystemUtils.CountFiles(Path.Combine(Name, directory), "en.md");
                yield return $"{marker}{directory} ({count})";
                i++;
            }
        }
    }

    public int Count => _watcher.Directories.Length + _watcher.Files.Length;
    public event EventHandler? DataChanged;
    public void Dispose()
    {
    }
    public DirectorySource(string path)
    {
        Name = path;
        _watcher = new DirectoryWatcher(path);
        Select = Count == 0 ? -1 : 0;
    }
    
    public int Select { get; private set; } = 0;

    public string Selected
    {
        get
        {
            if (Select == -1)
                return "";
            return _watcher.Directories.Concat(_watcher.Files).ElementAt(Select);
        }
    }

    public void SelectUp()
    {
        if (Select > 0)
        {
            Select--;
            DataChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void SelectDown()
    {
        if (Select < Count - 1)
        {
            Select++;
            DataChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
