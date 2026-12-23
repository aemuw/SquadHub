using SquadHub.Desktop.Common.Navigation;

namespace SquadHub.Desktop.Views;

public interface IMainView
{
    event EventHandler<MainSection>? NavigationRequested;

    void SetActiveSection(MainSection section);

    void ShowDashboard(string title, string subtitle);

    void ShowPlaceholder(string title, string subtitle, string description);
}
