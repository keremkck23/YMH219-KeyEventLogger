namespace KeyEventLogger;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form { Text = "KeyEventLogger", Width = 960, Height = 640 });
    }
}
