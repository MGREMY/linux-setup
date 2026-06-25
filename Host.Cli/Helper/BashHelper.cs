using System.Diagnostics;

namespace Host.Cli.Helper;

public static class BashHelper
{
    public struct BashExecResult
    {
        public int ExitCode { get; set; }
        public string? Output { get; set; }
        public string? Error { get; set; }
    }

    public static async Task<BashExecResult> ExecBashCommandAsync(string command, CancellationToken ct = default)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = Constant.BashPath,
            Arguments = $"-c \"{command}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = Process.Start(startInfo);

        if (process is null) throw new NullReferenceException(nameof(process));
        await process.WaitForExitAsync(ct);

        return new BashExecResult
        {
            ExitCode = process.ExitCode,
            Output = await process.StandardOutput.ReadToEndAsync(ct),
            Error = await process.StandardError.ReadToEndAsync(ct)
        };
    }
}