using System;
using System.Linq;

namespace AutoPalace.Engine;

/// <summary>
/// When to burn an incense. Barkbalm is the bosses' (double HP and a fairy that hits as hard as we do) and on a title climb
/// the last one is kept for floor 99 from floor 61 on, whatever happens; Poisonfruit kills a whole floor while nothing can hurt us; Mazeroot opens the way, lifts the
/// enchantments and turns what's on us into shrubs (Maygi, Enlil). Only one fairy at a time, and it stays for the floor.
/// </summary>
public static class IncensePolicy
{
    // The game's slot kinds, in the order of its sheet.
    public const byte Poisonfruit = 1, Mazeroot = 2, Barkbalm = 3;

    /// <summary>From here on a title climb's last Barkbalm is floor 99's: no boss, clock or lost fight takes it.</summary>
    private const int KeptFrom = 61;

    /// <summary>
    /// The boss whose adds enrage: none of 49 fights with a Barkbalm was lost there, 16 of 56 without one were, 12 of
    /// those with a Mazeroot or a Poisonfruit still in the bag.
    /// </summary>
    private const int ShrubletFloor = 10;

    /// <summary>
    /// From here on a Poisonfruit doesn't wait for low HP: attacks kill from full. On 81-98 no tank died of 255 floors with one monster
    /// on them at a time, 19 did of the 95 where it came to three or more. Nobody died after a Poisonfruit, 38 times.
    /// </summary>
    private const int CrowdKillsFrom = 81;
    private const int Crowd = 3;

    /// <summary>What to tell the player at a boss that would have got the Barkbalm, were it not the last one of a title climb; null otherwise.</summary>
    public static string? Kept(byte[] stones, StoneMoment m)
        => m.Boss && m.Title && m.Floor is >= KeptFrom and < 99 && stones.Count(s => s == Barkbalm) == 1
            ? "The last Barkbalm is kept for floor 99, so this boss goes without it." : null;

    /// <summary>The slot to use now and why; null for none.</summary>
    /// <param name="stones">Which incense each slot holds, 0 for none.</param>
    public static (int Slot, string Why)? Decide(byte[] stones, StoneMoment m)
    {
        int Slot(byte kind) => Array.IndexOf(stones, kind);
        var held = stones.Count(s => s != 0);
        if (held == 0) return null;
        var barks = stones.Count(s => s == Barkbalm);
        var keep = m.Title && m.Floor >= KeptFrom && barks == 1;

        if (m.Boss)
        {
            // Kept for this fight alone: pulled before it was used, it still goes. By hand it went through in the fight.
            if (m.Floor == 99 && m.InCombat && barks > 0) return (Slot(Barkbalm), "the last boss, already on us");
            // Poisonfruit's ten seconds without harm cover the shrublets' enrage. The fairies take a cast: before the pull.
            if (m.InCombat)
                return m.Floor == ShrubletFloor && Slot(Poisonfruit) >= 0 && (m.AddsEnraging || m.Dying)
                    ? (Slot(Poisonfruit), m.AddsEnraging ? "the shrublets are about to enrage" : $"HP {m.HpRatio:P0} on the boss") : null;
            if (m.Floor == 99)
                return barks > 0 ? (Slot(Barkbalm), "the last boss") : Slot(Mazeroot) >= 0 ? (Slot(Mazeroot), "the last boss, and no Barkbalm") : null;
            // The boss of 10 is the exception up to 20: its adds have to die in twenty seconds, and the fairy sees to that.
            // The others there die fast enough. 70 and 80 without it take three or four minutes more and nobody has died there,
            // and even the slowest sets had those minutes.
            // Mazeroot's fairy when there's no Barkbalm: it hits, heals and turns what's in front of it into harmless shrubs.
            if (m.Floor == ShrubletFloor && barks == 0 && Slot(Mazeroot) >= 0) return (Slot(Mazeroot), "the shrublets, and no Barkbalm");
            var spare = barks >= 2 || (!keep && m.Floor < 90);
            return barks > 0 && spare && (m.Floor > 20 || m.Floor == ShrubletFloor || held == stones.Length || m.SetLate) ? (Slot(Barkbalm), "the boss ahead") : null;
        }

        // The ones for a floor. Barkbalm only where another is left.
        var wipe = Slot(Poisonfruit) >= 0 ? Slot(Poisonfruit) : Slot(Mazeroot);
        var last = wipe >= 0 ? wipe : barks >= 2 ? Slot(Barkbalm) : -1;

        // About to lose a fight nothing else has dealt with.
        if (!m.Handled && ((m.Dying && !m.RaisingArmed) || (m.InCombat && m.Floor >= 71 && m.Aggro >= 2 && m.HpRatio < m.EmergencyHp)))
        {
            var rescue = wipe >= 0 ? wipe : keep ? -1 : Slot(Barkbalm);
            if (rescue >= 0) return (rescue, $"HP {m.HpRatio:P0} with {m.Aggro} on us");
        }
        if (!m.Handled && m.InCombat && m.Floor >= CrowdKillsFrom && Slot(Poisonfruit) >= 0)
        {
            if (m.Aggro >= Crowd) return (Slot(Poisonfruit), $"{m.Aggro} on us at once");
            if (m.HeldStill && m.Aggro >= 2) return (Slot(Poisonfruit), $"about to be held still with {m.Aggro} on us");
        }
        // A coffer with a fourth in it: that one takes its place. Until then all three stay for the deep floors, reached with an
        // empty bag one time in three when each full bag cost one. Poisonfruit is the one that saves a fight.
        if (m.Title && m.RoomWanted)
        {
            var spare = Slot(Mazeroot) >= 0 ? Slot(Mazeroot) : Slot(Poisonfruit);
            return spare >= 0 ? (spare, "three held and one more in the coffer: a free floor") : null;
        }
        if (last < 0 || m.PassageOpen || m.MonstersNear == 0) return null;

        // Mazeroot opens the way at once: the floors with a bad enchantment are the ones to skip.
        if (m.Floor >= 61 && m.BadEnchantment && !m.InCombat && Slot(Mazeroot) >= 0) return (Slot(Mazeroot), "a bad enchantment: the way opened at once");
        if (!m.Title && held == stones.Length) return (last, "three held: room for the silver coffers");
        if (wipe < 0) return null;
        if (m.Title && m.Floor >= 95) return (wipe, "95-98: the floors that end runs");
        if (m.Title && m.Floor >= 91 && held >= 2) return (wipe, "91-94: a spare one for the floor");
        return m.SetLate && held >= 2 ? (wipe, "the set's clock: a spare one for the floor") : null;
    }
}
