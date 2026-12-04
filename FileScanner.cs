using System;
using System.IO;
using System.IO.Abstractions;
using System.Linq;

public class FileScanner
{
    private readonly IFileSystem _fileSystem;

    public FileScanner(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    //TODO
    public IEnumerable<IFileInfo> Scan(
        string folderPath,
        bool recursive = true)
    {
        throw new NotImplementedException();
    }
}