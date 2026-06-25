using Spectre.Console;

namespace Host.Cli;

public static class Constant
{
    public const string BashPath = "/bin/bash";
    public static string TempDir => Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    public static string HomePath => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public static class Styles
    {
        public static readonly Style Title = new(foreground: Color.Blue);

        public static readonly Style Success = new(foreground: Color.Green, decoration: Decoration.Bold);

        public static readonly Style Error = new(foreground: Color.Red,
            decoration: Decoration.Bold | Decoration.Underline);

        public static readonly Spinner Spinner = Spinner.Known.BouncingBar;
        public static readonly Style SpinnerStyle = new(foreground: new Color(80, 200, 120));
    }
}