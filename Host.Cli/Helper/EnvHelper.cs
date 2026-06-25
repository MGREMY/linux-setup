namespace Host.Cli.Helper;

public static class EnvHelper
{
    public static async Task AppendToEnvFile(string envFile, string textToAppend, CancellationToken ct = default)
    {
        var homePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var envPath = Path.Combine(homePath, envFile);

        await using var fs = new FileStream(envPath, FileMode.Append);
        await using var sw = new StreamWriter(fs);

        ct.ThrowIfCancellationRequested();

        await sw.WriteLineAsync();
        await sw.WriteLineAsync(textToAppend);
    }
}