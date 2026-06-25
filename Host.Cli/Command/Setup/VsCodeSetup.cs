namespace Host.Cli.Command.Setup;

public class VsCodeSetup : ISetup
{
    public SetupType Type =>  SetupType.VsCode;
    
    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}