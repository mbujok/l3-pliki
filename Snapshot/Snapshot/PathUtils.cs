namespace Snapshot;

public static class PathUtils
{
    public static bool IsInside(string path, string directory)
    {
        var diff = Path.GetRelativePath(directory, path);
        if (diff == ".." || Path.IsPathRooted(diff) || diff.StartsWith(".." + Path.DirectorySeparatorChar))
            return false;
        return true;
    }
}