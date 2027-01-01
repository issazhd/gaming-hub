namespace GamingHub.Core.Displays;

/// <summary>Sizes are in device-independent units, after Windows display scaling.</summary>
public static class HubLayout
{
    public static double Scale(double width, double height)
    {
        // Keep the navigation and toolbar intact on small screens. Give a large desktop
        // more space for games before enlarging the controls for couch viewing.
        double fit = Math.Min(width / 1200, height / 690);
        return fit < 1 ? Math.Max(0.65, fit) : Math.Clamp(Math.Min(width / 1920, height / 1080), 1, 1.6);
    }

    public static (double Width, double Height) LibraryTile(double panelWidth, double height)
    {
        const double gap = 12, insets = 42, captionAndBorder = 56;
        double available = Math.Max(100, panelWidth - insets);
        // Leave room for two rows and their captions at 720p. Keep the covers at 2:3.
        double ideal = Math.Clamp(height * 0.15, 102, 164);
        int columns = Math.Max(1, (int)(available / (ideal + gap)));
        double width = Math.Floor(available / columns - gap);
        return (width, Math.Round((width - 6) * 1.5) + captionAndBorder);
    }
}
