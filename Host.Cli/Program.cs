using Host.Cli;
using Host.Cli.Command;
using Host.Cli.Command.Setup;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;

var services = new ServiceCollection();

services.AddHttpClient();

services.AddScoped<ISetupFactory, SetupFactory>();

services.AddKeyedSingleton<ISetup, OmZshSetup>(SetupType.OmZsh);
services.AddKeyedSingleton<ISetup, DockerSetup>(SetupType.Docker);
services.AddKeyedSingleton<ISetup, DotnetSetup>(SetupType.Dotnet);
services.AddKeyedSingleton<ISetup, NvmSetup>(SetupType.Nvm);
services.AddKeyedSingleton<ISetup, PnpmSetup>(SetupType.Pnpm);
services.AddKeyedSingleton<ISetup, GitSetup>(SetupType.Git);
services.AddKeyedSingleton<ISetup, NeovimSetup>(SetupType.Neovim);
services.AddKeyedSingleton<ISetup, JetbrainsToolboxSetup>(SetupType.JetbrainsToolbox);
services.AddKeyedSingleton<ISetup, VsCodeSetup>(SetupType.VsCode);

var app = new CommandApp<SetupCommand>(new TypeRegistrar(services));
return await app.RunAsync(args);