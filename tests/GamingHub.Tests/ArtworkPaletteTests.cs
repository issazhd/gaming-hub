using GamingHub.Core.Games;

namespace GamingHub.Tests;

public class ArtworkPaletteTests
{
    [Fact]
    public void MissingOrMonochromeArtworkKeepsDefaultAccent()
    {
        byte[] gray = [255, 255, 255, 255, 20, 20, 20, 255, 120, 121, 128, 255];
        Assert.Equal(ArtworkPalette.Accent([]), ArtworkPalette.Accent(gray));
    }

    [Fact]
    public void TransparentPixelsAndLoneHighlightsDoNotTintTheInterface()
    {
        byte[] pixels = [0, 0, 255, 255, 0, 0, 255, 0, 0, 0, 255, 0, 0, 0, 255, 0];
        Assert.Equal(ArtworkPalette.Accent([]), ArtworkPalette.Accent(pixels));
    }

    [Fact]
    public void DarkRedArtworkOutweighsASingleBlueHighlight()
    {
        byte[] pixels = [255, 0, 0, 255, 5, 5, 220, 255, 10, 10, 222, 255, 5, 5, 225, 255, 4, 4, 210, 255];
        var accent = ArtworkPalette.Accent(pixels);
        Assert.Equal(255, accent.R);
        Assert.True(accent.B < 100 && accent.G < 100);
    }
}
