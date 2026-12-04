using System;
using Testably.Abstractions.Testing;

namespace SpyBasic.Lib;

public static class MockFileSystemFactory
{
    public static MockFileSystem Create()
    {
        var fileSystem = new MockFileSystem();

        fileSystem.Directory.CreateDirectory("root");
        fileSystem.Directory.CreateDirectory("root/documents");
        fileSystem.Directory.CreateDirectory("root/archive");

        // Spełnia wszystkie warunki
        CreateFile(fileSystem,
            "root/documents/secret-document.txt",
            30 * 1024,
            new DateTime(2025, 5, 1));

        // Nie zawiera secret w nazwie
        CreateFile(fileSystem,
            "root/documents/document.txt",
            20 * 1024,
            new DateTime(2025, 5, 1));

        // Za duży plik
        CreateFile(fileSystem,
            "root/documents/secret-large.txt",
            100 * 1024,
            new DateTime(2025, 5, 1));

        // Zbyt późna modyfikacja
        CreateFile(fileSystem,
            "root/documents/secret-new.txt",
            30 * 1024,
            new DateTime(2025, 8, 1));

        // Nazwa zawiera SECRET (test niewrażliwości na wielkość liter)
        CreateFile(fileSystem,
            "root/documents/SECRET-config.txt",
            40 * 1024,
            new DateTime(2025, 4, 1));

        // Plik dokładnie 50 KB
        CreateFile(fileSystem,
            "root/documents/secret-boundary.txt",
            50 * 1024,
            new DateTime(2025, 4, 1));

        // Plik zmodyfikowany dokładnie 01.07.2025
        CreateFile(fileSystem,
            "root/archive/secret-archive.txt",
            20 * 1024,
            new DateTime(2025, 7, 1));

        return fileSystem;
    }

    private static void CreateFile(
        MockFileSystem fileSystem,
        string path,
        int sizeInBytes,
        DateTime lastWriteTime)
    {
        fileSystem.File.WriteAllBytes(
            path,
            new byte[sizeInBytes]);

        var fileInfo = fileSystem.FileInfo.New(path);

        fileInfo.CreationTime = lastWriteTime;
        fileInfo.LastWriteTime = lastWriteTime;
    }
}