using System.IO;
using System.IO.Abstractions;

namespace SpyBasic.Lib;

public sealed class CaesarStream : Stream
{
    private readonly Stream _innerStream;
    private readonly int _shift;

    public CaesarStream(
        Stream innerStream,
        int shift,
        bool leaveOpen = false)
    {
        ArgumentNullException.ThrowIfNull(innerStream);

        _innerStream = innerStream;
        _shift = ((shift % 256) + 256) % 256;
    }

    //TODO: READ and WRITE

    public override bool CanRead => _innerStream.CanRead;
    public override bool CanWrite => _innerStream.CanWrite;
    public override bool CanSeek => _innerStream.CanSeek;

    public override long Length => _innerStream.Length;

    public override long Position
    {
        get => _innerStream.Position;
        set => _innerStream.Position = value;
    }

    public override long Seek(long offset, SeekOrigin origin)
        => _innerStream.Seek(offset, origin);

    public override void SetLength(long value)
        => _innerStream.SetLength(value);

    public override void Flush()
        => _innerStream.Flush();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _innerStream.Dispose();

        base.Dispose(disposing);
    }
}