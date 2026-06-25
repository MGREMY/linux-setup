namespace Host.Cli.Command;

public enum SetupType
{
    Dotnet,
    Nvm,
    Pnpm,
    OmZsh,
    Neovim,
    JetbrainsToolbox,
    VsCode,
    Git,
}

public interface ISetup
{
    SetupType Type { get; }
    Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default);
}