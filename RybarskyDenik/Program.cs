using RybarskyDenik.Services;

namespace RybarskyDenik;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // First run only: fills the JSON files with a few sample spots and catches.
        SampleData.EnsureCreated();

        Application.Run(new MainForm());
    }
}
