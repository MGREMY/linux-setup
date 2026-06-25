using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Host.Cli.Command;

public class SetupCommandSetting : CommandSettings
{
    [CommandOption("--verbose")]
    [DefaultValue("false")]
    public bool Verbose { get; set; }

    [CommandOption("--rc-file")]
    [DefaultValue(".bashrc")]
    [Description("Where your bash config file is located")]
    public string RcFile { get; set; } = ".bashrc";
}

internal class SetupCommand : AsyncCommand<SetupCommandSetting>
{
    private readonly IAnsiConsole _console;
    private readonly ISetupFactory _setupFactory;

    public SetupCommand(IAnsiConsole console, ISetupFactory setupFactory)
    {
        _console = console;
        _setupFactory = setupFactory;
    }

    protected override async Task<int> ExecuteAsync(
        CommandContext context,
        SetupCommandSetting commandSettings,
        CancellationToken ct)
    {
        _console.Clear();
        _console.Write(new FigletText("setup-linux")
        {
            Color = Color.Blue,
            Justification = Justify.Center,
        });
        _console.Write(new Text("Version 1.0.0", new Style(Color.Grey))
        {
            Justification = Justify.Center,
        });

        var setupPrompt = new MultiSelectionPrompt<string>()
            .Title("Select one or more setup:")
            .Required()
            .PageSize(int.MaxValue)
            .AddChoiceGroup("development", [
                nameof(SetupType.Dotnet),
                nameof(SetupType.Nvm),
                nameof(SetupType.Pnpm),
                nameof(SetupType.Git),
            ])
            .AddChoiceGroup("tools", [
                nameof(SetupType.OmZsh),
                nameof(SetupType.Docker),
            ])
            .AddChoiceGroup("IDE", [
                nameof(SetupType.JetbrainsToolbox),
                nameof(SetupType.VsCode),
                nameof(SetupType.Neovim),
            ]);

        var selectedSetups = _console.Prompt(setupPrompt);

        _console.WriteLine($"Selected setup: {string.Join(", ", selectedSetups)}");
        _console.WriteLine();

        try
        {
            // Order by for priorities: 0 = more important so first in list
            foreach (var selectedSetup in selectedSetups.Select(Enum.Parse<SetupType>).OrderBy(x => x))
            {
                var setup = _setupFactory.GetSetup(selectedSetup);
                var result = await setup.Setup(commandSettings, ct);

                if (result != 0) return result;
            }

            return 0;
        }
        catch (Exception e)
        {
            _console.WriteException(e);

            return 1;
        }
    }
}