using Microsoft.Extensions.DependencyInjection;
using SquadHub.Desktop.Forms;

namespace SquadHub.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();

        services.AddTransient<MainForm>();

        using var serviceProvider = services.BuildServiceProvider();

        var mainForm = serviceProvider.GetRequiredService<MainForm>();

        Application.Run(mainForm);
    }
}