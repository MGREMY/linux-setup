namespace Host.Cli.Command.Setup;

public class GitSetup : ISetup
{
    public SetupType Type => SetupType.Git;

    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}