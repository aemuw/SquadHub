namespace SquadHub.Desktop.Common.Theme;

internal static class NavigationTheme
{
    private static readonly Color ActiveBackground = Color.FromArgb(232, 239, 247);
    private static readonly Color ActiveForeground = Color.FromArgb(41, 75, 112);
    private static readonly Color NormalBackground = Color.White;
    private static readonly Color NormalForeground = Color.FromArgb(66, 84, 102);
    private static readonly Color HoverBackground = Color.FromArgb(244, 247, 250);

    public static void Apply(Button button, bool isActive)
    {
        button.BackColor = isActive ? ActiveBackground : NormalBackground;
        button.ForeColor = isActive ? ActiveForeground : NormalForeground;
        button.FlatAppearance.MouseOverBackColor = isActive ? ActiveBackground : HoverBackground;
    }
}
