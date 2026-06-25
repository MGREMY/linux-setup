namespace Host.Cli.Command;

public enum SetupType
{
    OmZsh = 0,
    Docker = 1,
    Dotnet = 2,
    Nvm,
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