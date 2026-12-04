using System.IO.Enumeration;
namespace Snapshot;

public class DirectoryScanner(string rootDirectory, IReadOnlyList<string> ignorePatterns)
{
    public string RootDirectory { get; } = Path.GetFullPath(rootDirectory);

    public string ToRelativePath(string fullPath)
    {
        return Path.GetRelativePath(RootDirectory, fullPath).Replace(Path.DirectorySeparatorChar, '/');
    }

    public bool IsIgnored(string relativePath)
    {
        string[] segments = relativePath.Split('/');
        foreach (var segment in segments)
        {
            foreach (var pattern in ignorePatterns)
            {
                if (FileSystemName.MatchesSimpleExpression(pattern, segment))
                    return true;
            }
        }
        return false;
    }

    public IEnumerable<FileEntry> Scan()
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true
        };
        DirectoryInfo dir = new DirectoryInfo(RootDirectory);
        foreach (FileInfo file in dir.EnumerateFiles("*",options))
        {
            string relativePath = ToRelativePath(file.FullName);
            if(IsIgnored(relativePath))
                continue;
            yield return new FileEntry(relativePath,file.FullName,file.Length,file.LastWriteTime);
        }
    }
}