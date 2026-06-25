namespace Host.Cli.Command.Setup;

public class NvmSetup : ISetup
{
    public SetupType Type =>  SetupType.Nvm;
    
    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}