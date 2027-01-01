using GamingHub.Core.Displays;

namespace GamingHub.Tests;

public class HubLayoutTests
{
    [Theory]
    [InlineData(1024, 576)]
    [InlineData(1280, 720)]
    [InlineData(1366, 768)]
    [InlineData(1440, 810)]
    [InlineData(1920, 1080)]
    [InlineData(2560, 1440)]
    [InlineData(3840, 2160)]
    public void ShellFitsToolbarAndTwoFullRows(double width, double height)
    {
        double scale = HubLayout.Scale(width, height);
        double panelWidth = width / scale - 96;
        var tile = HubLayout.LibraryTile(panelWidth, height / scale);
        Assert.True(panelWidth >= 1104);
        Assert.True(2 * (tile.Height + 10) <= height / scale - 245);
        Assert.InRange(tile.Height - 56 - 1.5 * (tile.Width - 6), -0.5, 0.5);
    }

    [Fact]
    public void LargeDesktopKeepsMoreColumnsThanFullHd()
    {
        static int Columns(double width, double height)
        {
            double scale = HubLayout.Scale(width, height);
            double panel = width / scale - 96;
            var tile = HubLayout.LibraryTile(panel, height / scale);
            return (int)((panel - 42) / (tile.Width + 12));
        }
        Assert.True(Columns(3840, 2160) > Columns(1920, 1080));
        Assert.Equal(1, HubLayout.Scale(1920, 1080));
    }
}
