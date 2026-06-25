namespace Host.Cli.Command.Setup;

public class NeovimSetup : ISetup
{
    public SetupType Type =>  SetupType.Neovim;
    
    public Task<int> Setup(SetupCommandSetting setting, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}