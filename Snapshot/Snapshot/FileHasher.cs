namespace Snapshot;
using System.Security.Cryptography;

public static class FileHasher
{
    public static string ComputeSha256(string path)
    {
        using var stream = File.OpenRead(path);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] buffer = new byte[64 * 1024];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            hash.AppendData(buffer,0,read);
        }
        var shortcut = hash.GetHashAndReset();
        return Convert.ToHexStringLower(shortcut);
    }
}