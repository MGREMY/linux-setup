namespace Host.Cli.Command;

public enum SetupType
{
    OmZsh = 0,
    Dotnet = 1,
    Nvm = 2,
    Pnpm,
    Git,
    Neovim,
    JetbrainsToolbox,
    VsCode,
}

public interface ISetup
{
    SetupType Type { get; }
    Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default);
}