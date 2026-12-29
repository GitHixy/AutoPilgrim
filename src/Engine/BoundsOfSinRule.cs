using System;

namespace AutoPalace.Engine;

/// <summary>
/// Devoured Eater's Bounds of Sin (floor 99): bound in the middle of twelve pillars that land one after the other, 30 degrees
/// apart, and a blast over all of it at the end. A pillar throws us out of the arena, dead at any HP. The only way out is over
/// the last one's place before it lands: the first two, next to it on the other side, are down by then.
/// </summary>
public static class BoundsOfSinRule
{
    /// <summary>The blast reaches 8 y from the middle.</summary>
    private const float Out = 10.3f;

    /// <summary>Where to run, from the arena's centre, given where the first two pillars land. Null when they aren't neighbours.</summary>
    public static (float X, float Z)? Exit((float X, float Z) first, (float X, float Z) second)
    {
        var a = MathF.Atan2(first.X, first.Z);
        var step = MathF.IEEERemainder(MathF.Atan2(second.X, second.Z) - a, MathF.Tau);
        if (MathF.Abs(step) is < 0.35f or > 0.7f) return null;
        return (MathF.Sin(a - step) * Out, MathF.Cos(a - step) * Out);
    }
}
