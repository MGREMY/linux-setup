namespace Host.Cli.Command.Setup;

public class OmZshSetup : ISetup
{
    public SetupType Type =>  SetupType.OmZsh;
    
    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}