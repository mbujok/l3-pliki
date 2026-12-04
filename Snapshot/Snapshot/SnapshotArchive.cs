namespace Snapshot;
using System.IO.Compression;

public static class SnapshotArchive
{
    public const string ManifestEntryName = "manifest.txt";
    public const string FilesPrefix = "files/";

    public static List<string> List(string repository)
    {
        if (!Directory.Exists(repository))
            return new List<string>();
        return Directory.EnumerateFiles(repository,"snapshot-*.zip").OrderBy(x=>x, StringComparer.Ordinal).ToList();
    }

    public static string Create(string repository, Manifest manifest, IEnumerable<FileEntry> filesToStore)
    {
        Directory.CreateDirectory(repository);
        string zip_name = $"snapshot-{DateTime.UtcNow:yyyyMMdd-HHmmss}.zip";
        string zip_path = Path.Combine(repository, zip_name);
        using var archive = ZipFile.Open(zip_path, ZipArchiveMode.Create);
        foreach (FileEntry file in filesToStore)
        {
            ZipArchiveEntry entry = archive.CreateEntry(FilesPrefix + file.RelativePath, CompressionLevel.Optimal);
            entry.LastWriteTime = file.LastWriteTime;
            // Only one entry can be open at a time, so the entry stream is disposed
            // at the end of each iteration, before the next entry is created
            using Stream entryStream = entry.Open();
            using FileStream source = File.OpenRead(file.FullPath);
            source.CopyTo(entryStream);
        }
        var manifestEntry = archive.CreateEntry(ManifestEntryName);
        using Stream manifestStream = manifestEntry.Open();
        manifest.WriteTo(manifestStream);
        return zip_path;
    }

    public static Manifest ReadManifest(string snapshotPath)
    {
        using var archive = ZipFile.OpenRead(snapshotPath);
        foreach (var entry in archive.Entries)
        {
            if (entry.Name == "manifest.txt")
            {
                using var stream = entry.Open();
                return Manifest.ReadFrom(stream);
            }
        }
        throw new InvalidDataException("Manifest not found");
    }

    public record RestoreResult(string SnapshotName, int FileCount, long TotalSize, int ChecksumErrors);

    public static RestoreResult Restore(string repository, string target, string? snapshotName,
        Action<string>? log = null)
    {
       // 1. Znalezienie indeksu migawki
    List<string> snapshots = List(repository);

    int snp_index;

    if (snapshotName is null)
    {
        snp_index = snapshots.Count - 1;
    }
    else
    {
        snp_index = snapshots.FindIndex(
            x => Path.GetFileNameWithoutExtension(x) == snapshotName);
    }

    if (snp_index == -1)
        throw new FileNotFoundException("Snapshot not found");


    // 2. Sprawdzenie i utworzenie katalogu docelowego
    if (Directory.Exists(target) &&
        Directory.EnumerateFileSystemEntries(target).Any())
    {
        throw new IOException("Target directory is not empty");
    }

    Directory.CreateDirectory(target);


    // 3. Wypakowywanie kolejnych migawek
    for (int i = 0; i <= snp_index; i++)
    {
        using var archive = ZipFile.OpenRead(snapshots[i]);

        int extractedFiles = 0;

        foreach (var entry in archive.Entries)
        {
            if (!entry.FullName.StartsWith(
                    FilesPrefix, StringComparison.Ordinal))
                continue;

            string relativePath = entry.FullName[FilesPrefix.Length..];

            string destination = Path.Combine(target, relativePath);

            Directory.CreateDirectory(
                Path.GetDirectoryName(destination)!);

            entry.ExtractToFile(destination, overwrite: true);

            extractedFiles++;
        }

        log?.Invoke(
            $"{Path.GetFileNameWithoutExtension(snapshots[i])}: " +
            $"{extractedFiles} files extracted");
    }


    // 4. Usuwanie plików, których nie ma w manifeście
    Manifest manifest = ReadManifest(snapshots[snp_index]);

    foreach (string file in Directory.EnumerateFiles(
                 target, "*", SearchOption.AllDirectories))
    {
        string relativePath = Path.GetRelativePath(target, file)
            .Replace(Path.DirectorySeparatorChar, '/');

        if (!manifest.Contains(relativePath))
        {
            File.Delete(file);
        }
    }


    // 5. Weryfikacja skrótów odtworzonych plików
    int checksumErrors = 0;

    foreach (var entry in manifest.Entries)
    {
        string path = Path.Combine(target, entry.Path);

        if (!File.Exists(path))
        {
            checksumErrors++;
            continue;
        }

        string hash = FileHasher.ComputeSha256(path);

        if (hash != entry.Hash)
        {
            checksumErrors++;
        }
    }


    // Zwrócenie wyniku
    return new RestoreResult(
        Path.GetFileNameWithoutExtension(snapshots[snp_index]),
        manifest.Count,
        manifest.TotalSize,
        checksumErrors);
    }
}
