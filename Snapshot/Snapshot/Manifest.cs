namespace Snapshot;

public record ManifestEntry(string Path, long Size, string Hash);

public class Manifest
{
    private readonly SortedDictionary<string, ManifestEntry> _entries = new(StringComparer.Ordinal);
    public IReadOnlyCollection<ManifestEntry> Entries => _entries.Values;
    public int Count => _entries.Count;
    public long TotalSize => _entries.Values.Sum(e => e.Size);

    public void Add(ManifestEntry entry)
    {
        _entries.Add(entry.Path, entry);
    }

    public bool Contains(string path)
    {
        return _entries.ContainsKey(path);
    }

    public ChangeKind Classify(ManifestEntry current)
    {
        if (!Contains(current.Path))
            return ChangeKind.New;
        if (_entries[current.Path].Hash == current.Hash)
            return ChangeKind.Unchanged;
        return ChangeKind.Modified;
    }

    public void WriteTo(Stream stream)
    {
        using var writer = new StreamWriter(stream,leaveOpen: true);
        writer.WriteLine("# Snapshot manifest v1");
        foreach (var entry in _entries.Values)
        {
            writer.WriteLine($"{entry.Hash} {entry.Size} {entry.Path}");
        }
    }

    public static Manifest ReadFrom(Stream stream)
    {
        var result = new Manifest();
        using var reader = new StreamReader(stream, leaveOpen: true);
        string[] elements;
        while (reader.ReadLine() is { } line)
        {
            if(string.IsNullOrWhiteSpace(line)||line.StartsWith("#"))
                continue;
            elements = line.Split(' ', 3);
            if (elements.Length != 3)
                throw new InvalidDataException("Invalid manifest entry");
            if(!long.TryParse(elements[1], out long size))
                throw new InvalidDataException("Invalid file size");
            var record = new ManifestEntry(elements[2], size, elements[0]);
            result.Add(record);
        }
        return result;
    }

    public void Save(string path)
    {
        using var stream = File.Create(path);
        WriteTo(stream);
    }

    public static Manifest Load(string path)
    {
        using var stream = File.OpenRead(path);
        return ReadFrom(stream);
    }
}