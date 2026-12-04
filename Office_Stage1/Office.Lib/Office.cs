using System.Globalization;
using System.IO.Abstractions;
using System.Text.RegularExpressions;

namespace Office.Lib;

// Odtworzone metody pomocnicze; oryginalnego szkieletu nie dostarczono.
public partial class Office
{
    public IFileSystem FileSystem { get; }
    public string Directory { get; }

    public Office(IFileSystem fileSystem, string directory)
    {
        FileSystem = fileSystem;
        Directory = directory;
        FileSystem.Directory.CreateDirectory(Directory);
    }

    public string PathOf(int entity, IEnumerable<int> components)
    {
        string ids = string.Concat(components.Distinct().OrderBy(id => id)
            .Select(id => "c" + id.ToString(CultureInfo.InvariantCulture)));
        return FileSystem.Path.Combine(Directory,
            entity.ToString(CultureInfo.InvariantCulture) + "_" + ids + ".ecs");
    }

    public (int Entity, int[] Components) GetEntityAndComponents(string fileName)
    {
        Match match = Regex.Match(fileName, @"\A([0-9]+)_((?:c[0-9]+)*)\.ecs\z");
        if (!match.Success)
            throw new FormatException($"Invalid ECS file name: {fileName}");

        int entity = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        int[] components = Regex.Matches(match.Groups[2].Value, @"c([0-9]+)")
            .Cast<Match>()
            .Select(m => int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture))
            .ToArray();
        return (entity, components);
    }

    public string GetPath(int entity)
    {
        foreach (string path in FileSystem.Directory.EnumerateFiles(Directory, "*.ecs"))
        {
            string name = FileSystem.Path.GetFileName(path);
            if (!Regex.IsMatch(name, @"\A[0-9]+_(?:c[0-9]+)*\.ecs\z"))
                continue;
            if (GetEntityAndComponents(name).Entity == entity)
                return path;
        }
        throw new EntityNotFoundException(entity);
    }

    // Metoda pomocnicza do uruchomienia przykładu.
    public void CreateEntity(int entity)
    {
        if (entity < 0) throw new ArgumentOutOfRangeException(nameof(entity));
        try { GetPath(entity); }
        catch (EntityNotFoundException)
        {
            FileSystem.File.WriteAllText(PathOf(entity, Array.Empty<int>()), "");
            return;
        }
        throw new InvalidOperationException($"Entity {entity} already exists.");
    }
}
