namespace Snapshot;

public sealed record FileEntry(string RelativePath, string FullPath, long Size, DateTime LastWriteTime);