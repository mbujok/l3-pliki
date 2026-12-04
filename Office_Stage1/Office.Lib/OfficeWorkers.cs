using System.Globalization;

namespace Office.Lib;

public partial class Office
{
    // STAGE 1 — 0,5 pkt
    public string? ReadValue(string path, int componentId)
    {
        string prefix = "c" + componentId.ToString(CultureInfo.InvariantCulture) + "=";

        foreach (string line in FileSystem.File.ReadLines(path))
        {
            if (line.StartsWith(prefix, StringComparison.Ordinal))
                return line.Substring(prefix.Length);
        }

        return null;
    }
    
    // STAGE 1 — 1,5 pkt
    public void WriteValue(string path, int componentId, string? value)
    {
        string prefix = "c" + componentId.ToString(CultureInfo.InvariantCulture) + "=";
        List<string> lines = FileSystem.File.ReadAllLines(path).ToList();
        int index = lines.FindIndex(line => line.StartsWith(prefix, StringComparison.Ordinal));

        if (value is null)
        {
            if (index >= 0)
                lines.RemoveAt(index);
        }
        else if (index >= 0)
        {
            lines[index] = prefix + value;
        }
        else
        {
            lines.Add(prefix + value);
        }

        FileSystem.File.WriteAllLines(path, lines);
    }

    // STAGE 1 — 1 pkt
    public void AddComponent<T>(int entity, T component) where T : IComponent
    {
        string path = GetPath(entity);
        var (_, components) = GetEntityAndComponents(FileSystem.Path.GetFileName(path));

        if (components.Contains(T.Id))
            throw new InvalidOperationException($"Component {T.Id} already exists.");

        string newPath = PathOf(entity, components.Append(T.Id));
        FileSystem.File.Move(path, newPath);
        WriteValue(newPath, T.Id, component.ToString());
    }

    // STAGE 1 — 1 pkt
    public bool RemoveComponent<T>(int entity) where T : IComponent
    {
        string path = GetPath(entity);
        var (_, components) = GetEntityAndComponents(FileSystem.Path.GetFileName(path));

        if (!components.Contains(T.Id))
            return false;

        string newPath = PathOf(entity, components.Where(id => id != T.Id));
        FileSystem.File.Move(path, newPath);
        WriteValue(newPath, T.Id, null);
        return true;
    }
}
