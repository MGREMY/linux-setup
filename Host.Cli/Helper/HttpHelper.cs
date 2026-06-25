namespace Host.Cli.Helper;

public static class HttpHelper
{
    public static async Task DownloadFileAsync(
        HttpClient client,
        string url,
        string filePath,
        CancellationToken ct = default)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (directory is not null) Directory.CreateDirectory(directory);

        await using var httpStream = await client.GetStreamAsync(url, ct);
        await using var fs = new FileStream(filePath, FileMode.OpenOrCreate);

        await httpStream.CopyToAsync(fs, ct);
    }
}