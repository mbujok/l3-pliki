using System.ComponentModel;

namespace Snapshot;

public class ConsoleReporter : IDisposable
{
    private readonly BackupEngine _engine;
    public ConsoleReporter(BackupEngine engine)
    {
        _engine = engine;
        _engine.FileProcessed += HandleFileProcessed;
        _engine.ProgressChanged += HandleProgressChanged;
        _engine.Completed += HandleCompleted;
    }

    public void Dispose()
    {
        _engine.FileProcessed -= HandleFileProcessed;
        _engine.ProgressChanged -= HandleProgressChanged;
        _engine.Completed -= HandleCompleted;
    }
    
    private void HandleFileProcessed(object? sender, FileProcessedEventArgs e)
    {
        if (e.Kind != ChangeKind.Unchanged)
            return;
        string message = $"{e.Kind.ToSymbol()} {e.File.RelativePath}";
        Console.Write("\r" + message.PadRight(100));
    }

    private void HandleProgressChanged(object? sender, BackupProgressEventArgs e)
    {
        int width = 30;
        int filled = (int)(e.Fraction * width);
        int empty = width - filled;
        string bar = new string('#', filled) + new string('.', empty);
        string message = $"[{bar}] {e.Fraction:P0} " + $"({e.ProcessedFiles}/{e.TotalFiles} files, " + $"{e.ProcessedBytes.ToHumanSize()})";
        Console.Write("\r" + message.PadRight(100));
    }

    private void HandleCompleted(object? sender, BackupCompletedEventArgs e)
    {
        Console.WriteLine();
        var deleted = e.Summary.Changes.Where(x => x.Kind == ChangeKind.Deleted);
        foreach (var deletedItem in deleted)
            Console.WriteLine($"{deletedItem.Kind.ToSymbol()} {deletedItem.Path}");
        Console.WriteLine($"{e.Summary}");
    }
}