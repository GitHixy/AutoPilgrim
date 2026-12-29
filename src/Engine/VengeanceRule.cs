using System.Linq;

namespace AutoPalace.Engine;

/// <summary>What the puddles of floor 99 leave on us.</summary>
public enum Vengeance { None, Light, Dark }

/// <summary>
/// Eminent Grief takes damage only from those touched by light, Devoured Eater only by darkness. With about 25% of HP between
/// them both get Damage Up and heal, and the first at 1 HP waits there for the other. VBM changes only for their Drain Aether.
/// </summary>
public static class VengeanceRule
{
    /// <summary>The share of HP between them to change at, and the same once one of them is nearly down.</summary>
    public const float Apart = 0.10f, ApartAtTheEnd = 0.04f, TheEnd = 0.12f;

    /// <summary>The arena's puddles, from its centre: the dark ones are the light ones seen from the other side.</summary>
    private static readonly (float X, float Z)[] Light = [(3.5f, -3.5f), (-10.5f, -3.5f), (12f, -9.5f), (18.5f, 7.5f), (-4.5f, 12.5f)];

    /// <summary>The touch we need now instead of the one we have; null to stay as we are.</summary>
    public static Vengeance? Change(Vengeance now, float grief, float eater, bool griefDown, bool eaterDown)
    {
        if (now == Vengeance.None || (griefDown && eaterDown)) return null;
        var apart = System.MathF.Min(grief, eater) < TheEnd ? ApartAtTheEnd : Apart;
        var wanted = griefDown ? Vengeance.Dark
            : eaterDown ? Vengeance.Light
            : now == Vengeance.Light && eater - grief >= apart ? Vengeance.Dark
            : now == Vengeance.Dark && grief - eater >= apart ? Vengeance.Light : now;
        return wanted == now ? null : wanted;
    }

    /// <summary>The nearest puddle of that kind, from the arena's centre.</summary>
    public static (float X, float Z) Puddle(Vengeance kind, float x, float z)
        => Light.Select(p => kind == Vengeance.Light ? p : (X: -p.X, Z: -p.Z)).MinBy(p => (p.X - x) * (p.X - x) + (p.Z - z) * (p.Z - z));
}
