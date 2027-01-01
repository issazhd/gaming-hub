namespace GamingHub.Core.Games;

/// <summary>Find a strong recurring hue without letting black bars, white logos or a single bright pixel dominate.</summary>
public static class ArtworkPalette
{
    public static (byte R, byte G, byte B) Accent(ReadOnlySpan<byte> bgra)
    {
        Span<(int Weight, long R, long G, long B)> buckets = stackalloc (int, long, long, long)[12];
        buckets.Clear();
        int best = 0;
        for (int i = 0; i + 3 < bgra.Length; i += 4)
        {
            int r = bgra[i + 2], g = bgra[i + 1], b = bgra[i];
            int floor = Math.Min(r, Math.Min(g, b));
            int chroma = Math.Max(r, Math.Max(g, b)) - floor;
            if (bgra[i + 3] < 160 || chroma < 26) continue;

            float hue = System.Drawing.Color.FromArgb(r, g, b).GetHue();
            int index = (int)((hue + 15) / 30) % buckets.Length;
            ref var bin = ref buckets[index];
            bin.Weight += chroma;
            bin.R += r - floor;
            bin.G += g - floor;
            bin.B += b - floor;
            if (bin.Weight > buckets[best].Weight) best = index;
        }
        var dominant = buckets[best];
        if (dominant.Weight < 3 * 255) return (133, 184, 255);
        byte Channel(long sum) => (byte)(65 + 190 * sum / dominant.Weight);
        return (Channel(dominant.R), Channel(dominant.G), Channel(dominant.B));
    }
}
