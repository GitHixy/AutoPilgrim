namespace AutoPalace.Engine;

/// <summary>
/// The two Drain Aethers of floor 99 come together, one 5 s after the other. The light one misses those touched by light, the
/// dark one those touched by darkness: whoever keeps one touch takes the other, 26 to 45% of a tank's HP, and heals a boss by 4%.
/// </summary>
public static class DrainAetherRule
{
    /// <summary>The hit is counted a moment after the cast is over.</summary>
    public const double Lands = 0.5;

    /// <summary>The touch to have now, from the seconds left to each (below 0 once cast, null when it isn't coming).</summary>
    public static Vengeance Touch(double? light, double? dark)
    {
        var l = light > -Lands ? light : null;
        var d = dark > -Lands ? dark : null;
        return l == null && d == null ? Vengeance.None : d == null || l < d ? Vengeance.Light : Vengeance.Dark;
    }
}
