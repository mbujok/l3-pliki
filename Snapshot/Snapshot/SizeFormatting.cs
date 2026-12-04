namespace Snapshot;
using System.Globalization;
using System.IO;

public static class SizeFormatting
{
    public static string ToHumanSize(this long bytes)
    {
        double size = bytes;
        int count = 0;
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        while (size >= 1024 && count < units.Length - 1)
        {
            size /= 1024;
            count++;
        }
        if (count == 0)
            return $"{bytes} B";
        return string.Create(CultureInfo.InvariantCulture, $"{size:0.0} {units[count]}");
    }
}