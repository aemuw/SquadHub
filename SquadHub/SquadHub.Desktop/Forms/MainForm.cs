using SquadHub.Desktop.Common.Navigation;
using SquadHub.Desktop.Common.Theme;
using SquadHub.Desktop.Views;

namespace SquadHub.Desktop.Forms;

public partial class MainForm : Form, IMainView
{
    private readonly Dictionary<MainSection, Button> _navigationButtons;

    public event EventHandler<MainSection>? NavigationRequested;

    public MainForm()
    {
        InitializeComponent();

        _navigationButtons = new Dictionary<MainSection, Button>
        {
            [MainSection.Dashboard] = btnOverview,
            [MainSection.Players] = btnPlayers,
            [MainSection.Teams] = btnTeams,
            [MainSection.Sports] = btnSports,
            [MainSection.Medical] = btnMedical,
            [MainSection.Contracts] = btnContracts,
            [MainSection.Reports] = btnReports,
            [MainSection.Settings] = btnSettings
        };

        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        btnOverview.Click += BtnOverview_Click;
        btnPlayers.Click += BtnPlayers_Click;
        btnTeams.Click += BtnTeams_Click;
        btnSports.Click += BtnSports_Click;
        btnMedical.Click += BtnMedical_Click;
        btnContracts.Click += BtnContracts_Click;
        btnReports.Click += BtnReports_Click;
        btnSettings.Click += BtnSettings_Click;
    }

    #region Event handlers

    private void BtnOverview_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Dashboard);

    private void BtnPlayers_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Players);

    private void BtnTeams_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Teams);

    private void BtnSports_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Sports);

    private void BtnMedical_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Medical);

    private void BtnContracts_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Contracts);

    private void BtnReports_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Reports);

    private void BtnSettings_Click(object? sender, EventArgs e) => RequestNavigation(MainSection.Settings);

    private void RequestNavigation(MainSection section) => NavigationRequested?.Invoke(this, section);

    #endregion

    #region IMainView

    public void SetActiveSection(MainSection section)
    {
        foreach (var (buttonSection, button) in _navigationButtons)
        {
            NavigationTheme.Apply(button, buttonSection == section);
        }
    }

    public void ShowDashboard(string title, string subtitle)
    {
        SetHeader(title, subtitle);

        placeholderPanel.Visible = false;
        dashboardPanel.Visible = true;
    }

    public void ShowPlaceholder(string title, string subtitle, string description)
    {
        SetHeader(title, subtitle);
        lblPlaceholderTitle.Text = title;
        lblPlaceholderDescription.Text = description;

        dashboardPanel.Visible = false;
        placeholderPanel.Visible = true;
    }

    #endregion

    private void SetHeader(string title, string subtitle)
    {
        lblPageTitle.Text = title;
        lblPageSubtitle.Text = subtitle;
    }
}
