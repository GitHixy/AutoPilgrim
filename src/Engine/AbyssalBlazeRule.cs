using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoPalace.Engine;

/// <summary>
/// Eminent Grief's Abyssal Blaze (floor 99): eight crystals, four sending explosions along the arena and four across it, both
/// ways up to the walls, 4 y at a time. Two of them are 60 to 80% of a tank's HP each. VBM shows five explosions of each
/// trail, and the corner that looked free was where two of them ended.
/// </summary>
public static class AbyssalBlazeRule
{
    /// <summary>The arena, a step in from its walls.</summary>
    private const float West = -619f, East = -581f, North = -314f, South = -286f;

    /// <summary>The explosions reach 5 y; the rows and columns are 6 y apart, so one left out leaves this much.</summary>
    private const float Clear = 5.6f;

    public readonly record struct Crystal(float X, float Z, bool AlongX);

    /// <summary>The nearest spot no trail ever reaches; null when there's none.</summary>
    public static (float X, float Z)? Spot(IReadOnlyCollection<Crystal> crystals, float x, float z)
    {
        if (crystals.Count == 0) return null;
        (float X, float Z)? best = null;
        var nearest = float.MaxValue;
        for (var sx = West; sx <= East; sx += 0.5f)
        {
            if (crystals.Any(c => !c.AlongX && MathF.Abs(c.X - sx) < Clear)) continue;
            for (var sz = North; sz <= South; sz += 0.5f)
            {
                if (crystals.Any(c => c.AlongX && MathF.Abs(c.Z - sz) < Clear)) continue;
                var d = (sx - x) * (sx - x) + (sz - z) * (sz - z);
                if (d >= nearest) continue;
                nearest = d;
                best = (sx, sz);
            }
        }
        return best;
    }

    /// <summary>
    /// The crystals come in two lots, the first the way the boss's cast says, the second the other way. Given by when each was
    /// first seen; empty when they can't be told apart.
    /// </summary>
    public static List<Crystal> Sort(IEnumerable<(float X, float Z, double Seen)> crystals, bool firstAlongX)
    {
        var all = crystals.OrderBy(c => c.Seen).ToList();
        var split = 0;
        var gap = 0.5;
        for (var i = 1; i < all.Count; i++)
        {
            if (all[i].Seen - all[i - 1].Seen <= gap) continue;
            gap = all[i].Seen - all[i - 1].Seen;
            split = i;
        }
        return split == 0 ? [] : all.Select((c, i) => new Crystal(c.X, c.Z, i < split == firstAlongX)).ToList();
    }
}
