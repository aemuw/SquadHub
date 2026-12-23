using Microsoft.Extensions.DependencyInjection;
using SquadHub.Desktop.Forms;
using SquadHub.Desktop.Presenters;
using SquadHub.Desktop.Views;

namespace SquadHub.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();

        services.AddSingleton<MainForm>();
        services.AddSingleton<IMainView>(provider => provider.GetRequiredService<MainForm>());
        services.AddSingleton<MainPresenter>();

        using var serviceProvider = services.BuildServiceProvider();

        var presenter = serviceProvider.GetRequiredService<MainPresenter>();
        presenter.Initialize();

        Application.Run(serviceProvider.GetRequiredService<MainForm>());
    }
}
