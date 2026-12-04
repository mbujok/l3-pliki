namespace Snapshot;

public class BackupEngine(string sourceDirectory, string repositoryDirectory, IReadOnlyList<string> ignorePatterns)
{
    public string SourceDirectory { get; } = sourceDirectory;
    public string RepositoryDirectory { get; } = repositoryDirectory;
    
    public event EventHandler<FileFoundEventArgs>? FileFound;
    public event EventHandler<FileProcessedEventArgs>? FileProcessed;
    public event EventHandler<BackupProgressEventArgs>? ProgressChanged;
    public event EventHandler<BackupCompletedEventArgs>? Completed;

    protected virtual void OnFileFound(FileFoundEventArgs e) => FileFound?.Invoke(this, e);
    protected virtual void OnFileProcessed(FileProcessedEventArgs e) => FileProcessed?.Invoke(this, e);
    protected virtual void OnProgressChanged(BackupProgressEventArgs e) => ProgressChanged?.Invoke(this, e);
    protected virtual void OnCompleted(BackupCompletedEventArgs e) => Completed?.Invoke(this, e);

    public BackupSummary Run()
    {
        // NOWE 1: Pobranie manifestu z najnowszego ZIP-a
        string? snapshotPath = SnapshotArchive.List(RepositoryDirectory)
            .LastOrDefault();

        Manifest? previous = null;

        if (snapshotPath != null)
            previous = SnapshotArchive.ReadManifest(snapshotPath);

        var current = new Manifest();
        List<FileChange> changes = new();

        // NOWE 2: Lista nowych i zmodyfikowanych plików
        List<FileEntry> filesToStore = new();

        var scanner = new DirectoryScanner(SourceDirectory, ignorePatterns);
        List<FileEntry> files = new();

        foreach (var file in scanner.Scan()
                     .OrderBy(f => f.RelativePath, StringComparer.Ordinal))
        {
            var args = new FileFoundEventArgs(file);
            OnFileFound(args);

            if (!args.Cancel)
                files.Add(file);
        }

        int totalFiles = files.Count;
        long totalBytes = files.Sum(f => f.Size);

        int processedFiles = 0;
        long processedBytes = 0;

        foreach (var file in files)
        {
            var hash = FileHasher.ComputeSha256(file.FullPath);

            var entry = new ManifestEntry(
                file.RelativePath, file.Size, hash);

            current.Add(entry);

            ChangeKind kind = previous == null
                ? ChangeKind.New
                : previous.Classify(entry);

            changes.Add(new FileChange(file.RelativePath, kind));

            // NOWE 2: Zbieranie plików do zapisania w ZIP-ie
            if (kind == ChangeKind.New || kind == ChangeKind.Modified)
            {
                filesToStore.Add(file);
            }

            OnFileProcessed(new FileProcessedEventArgs(file, kind));

            processedFiles++;
            processedBytes += file.Size;

            OnProgressChanged(new BackupProgressEventArgs(
                processedFiles, totalFiles, processedBytes, totalBytes));
        }

        // Wykrywanie usuniętych plików
        if (previous != null)
        {
            foreach (var entry in previous.Entries)
            {
                if (!current.Contains(entry.Path))
                {
                    changes.Add(new FileChange(
                        entry.Path, ChangeKind.Deleted));
                }
            }
        }

        // NOWE 3: Tworzenie migawki tylko wtedy, gdy są zmiany
        string? newSnapshotPath = null;

        if (changes.Any(c => c.Kind != ChangeKind.Unchanged))
        {
            newSnapshotPath = SnapshotArchive.Create(
                RepositoryDirectory, current, filesToStore);
        }

        var summary = new BackupSummary(changes, newSnapshotPath);

        OnCompleted(new BackupCompletedEventArgs(summary));

        return summary;
    }
}