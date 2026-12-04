using ConsolePainter;
internal class FileSource : IDataSource<string>, IDisposable//Stage3.1, Stage 3.3
{
    public string Name { get; }

    public IEnumerable<string> Data
    {
        get
        {
            using var stream = new FileStream(Name, FileMode.Open, FileAccess.Read);
            using var reader = new StreamReader(stream);
            while (!reader.EndOfStream)
                yield return reader.ReadLine();
        }
    }

    public int Count { get; }

    public event EventHandler? DataChanged;

    public void Dispose()
    {
    }
    public FileSource(string directory, string path)
    {
        Name = Path.GetFileName(path);
    }
}
