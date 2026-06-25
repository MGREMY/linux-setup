using Host.Cli.Helper;
using Spectre.Console;

namespace Host.Cli.Command.Setup;

public class VsCodeSetup : ISetup
{
    public SetupType Type => SetupType.VsCode;

    private readonly IAnsiConsole _console;
    private readonly IHttpClientFactory _httpClientFactory;

    private const string InstallerDownloadUrl =
        "https://code.visualstudio.com/sha/download?build=stable&os=linux-deb-x64";

    private const string InstallerName = "vscode.deb";

    public VsCodeSetup(IAnsiConsole console, IHttpClientFactory httpClientFactory)
    {
        _console = console;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        var installScriptPath = Path.Combine(Constant.TempDir, InstallerName);

        await _console.Status()
            .Spinner(Constant.Styles.Spinner)
            .SpinnerStyle(Constant.Styles.SpinnerStyle)
            .StartAsync("Downloading...", async _ =>
            {
                using var client = _httpClientFactory.CreateClient(nameof(DotnetSetup));
                await HttpHelper.DownloadFileAsync(client, InstallerDownloadUrl, installScriptPath, ct);
            });

        await _console.Status()
            .Spinner(Constant.Styles.Spinner)
            .SpinnerStyle(Constant.Styles.SpinnerStyle)
            .StartAsync("Installing...", async _ =>
            {
                await BashHelper.ExecBashCommandAsync($"apt install {installScriptPath}", ct);

                _console.WriteLine($"Installation successful", Constant.Styles.Success);
            });

        return 0;
    }
}