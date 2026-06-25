namespace Host.Cli.Command.Setup;

public class JetbrainsToolboxSetup : ISetup
{
    public SetupType Type =>  SetupType.JetbrainsToolbox;
    
    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}