using SquadHub.Desktop.Common.Navigation;
using SquadHub.Desktop.Views;

namespace SquadHub.Desktop.Presenters;

public sealed class MainPresenter
{
    private readonly IMainView _view;

    public MainPresenter(IMainView view)
    {
        _view = view;
        _view.NavigationRequested += OnNavigationRequested;
    }

    public void Initialize() => NavigateTo(MainSection.Dashboard);

    private void OnNavigationRequested(object? sender, MainSection section) => NavigateTo(section);

    private void NavigateTo(MainSection section)
    {
        _view.SetActiveSection(section);

        switch (section)
        {
            case MainSection.Dashboard:
                _view.ShowDashboard("Огляд", "Загальна інформація про футбольний клуб");
                break;

            case MainSection.Players:
                ShowStub("Гравці", "Управління складом футбольного клубу");
                break;

            case MainSection.Teams:
                ShowStub("Команди та сезони", "Управління командами та їхніми складами");
                break;

            case MainSection.Sports:
                ShowStub("Спортивна діяльність", "Тренування, матчі та статистика");
                break;

            case MainSection.Medical:
                ShowStub("Медицина", "Медичне забезпечення гравців");
                break;

            case MainSection.Contracts:
                ShowStub("Контракти", "Управління контрактними відносинами");
                break;

            case MainSection.Reports:
                ShowStub("Звіти", "Аналітика та звітність футбольного клубу");
                break;

            case MainSection.Settings:
                ShowStub("Налаштування", "Параметри та адміністрування системи");
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(section), section, null);
        }
    }

    private void ShowStub(string title, string subtitle)
    {
        _view.ShowPlaceholder(
            title,
            subtitle,
            $"Модуль «{title}» буде реалізовано на наступних етапах розробки SquadHub.");
    }
}
