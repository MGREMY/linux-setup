namespace Host.Cli.Command.Setup;

public class DockerSetup : ISetup
{
    public SetupType Type => SetupType.Docker;
    
    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}