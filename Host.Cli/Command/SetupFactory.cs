using Microsoft.Extensions.DependencyInjection;

namespace Host.Cli.Command;

public interface ISetupFactory
{
    ISetup GetSetup(SetupType type);
}

public sealed class SetupFactory(IServiceProvider serviceProvider) : ISetupFactory
{
    public ISetup GetSetup(SetupType type)
    {
        return serviceProvider.GetRequiredKeyedService<ISetup>(type);
    }
}