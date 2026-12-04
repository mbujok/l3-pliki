using System.ComponentModel;

namespace Snapshot;

public class FileFoundEventArgs(FileEntry file) : CancelEventArgs
{
    public FileEntry File { get; } = file;
}

public class FileProcessedEventArgs(FileEntry file, ChangeKind kind) : EventArgs
{
    public FileEntry File { get; } = file;
    public ChangeKind Kind { get; } = kind;
}

public class BackupProgressEventArgs(int processedFiles, int totalFiles, long processedBytes, long totalBytes) : EventArgs
{
    public int ProcessedFiles { get; } =  processedFiles;
    public int TotalFiles { get; } =  totalFiles;
    public long ProcessedBytes { get; } = processedBytes;
    public long TotalBytes { get; } = totalBytes;
    public double Fraction
    {
        get
        {
            if(TotalBytes == 0)
                return 1;
            return Math.Clamp((double)processedBytes / totalBytes, 0, 1);
        }
    }
}

public class BackupCompletedEventArgs(BackupSummary summary) : EventArgs
{
    public BackupSummary Summary { get; } = summary;
}