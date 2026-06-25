namespace Host.Cli.Command.Setup;

public class PnpmSetup : ISetup
{
    public SetupType Type =>  SetupType.Pnpm;
    
    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}