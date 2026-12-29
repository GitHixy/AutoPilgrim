using System;
using AutoPalace.Dungeons;
using AutoPalace.Game;

namespace AutoPalace.Engine;

/// <summary>
/// Which pomander to use right now, if any, in Pilgrim's Traverse. Emergencies first, then cures, then the boss and
/// danger buffs, then the floor-start routine. The same shape as the Palace's rules, with three of its own in place of
/// Rage, Lust and Resolution: Haste (faster attacks, best with Strength), Purification (lifts ailments and blocks the
/// next one) and Devotion (a votive on the next floor that turns us into something that kills in a hit). "Maygi" and
/// "Enlil" are their Pilgrim's Traverse handbooks.
/// </summary>
public static class PilgrimPolicy
{
    public static (Pomander Pomander, string Why)? Decide(PomanderContext c)
    {
        var p = c.Palace;
        var cfg = c.Config;
        if (!cfg.AutoPomanders || c.Transfigured) return null;

        bool Has(Pomander x) => p.Count(x) > 0;
        bool Fresh(Pomander x) => Has(x) && !c.UsedThisFloor.Contains(x);
        var title = c.Kind == RunKind.Title;

        // No items: Serenity is the only way out. Early floors hardly need potions, and the last one is kept.
        if (c.ItemPenalty)
            return cfg.PomanderSerenity && !c.InCombat && Fresh(Pomander.Serenity) && (p.Floor > 60 || p.Count(Pomander.Serenity) >= 2)
                ? (Pomander.Serenity, "No items on this floor") : null;
        // Steel and Strength carry over floors: a new one while the last has more than two minutes left wastes it.
        bool Lasts(Pomander x) => x switch
        {
            Pomander.Steel => c.SteelLeft > 120,
            Pomander.Strength => c.StrengthLeft > 120,
            _ => false,
        };
        // A boss can take eight minutes, as long as one lasts: with another to spare it's renewed for nearly any gap.
        bool LastsTheBoss(Pomander x) => (x == Pomander.Steel ? c.SteelLeft : c.StrengthLeft) > (p.Count(x) >= 2 ? 420 : 240);
        // Witching for each new pack, never two on the same one.
        bool WitchingReady() => Has(Pomander.Witching)
                                && (!c.UsedThisFloor.Contains(Pomander.Witching)
                                    || (c.SinceWitching > TimeSpan.FromSeconds(25) && c.FreshAggro >= 2));
        // The last ones of a set belong to its boss, and there is one on every tenth floor and on 99.
        var hardSet = title && !p.IsBossFloor && p.Floor % 10 >= 6;
        bool Spare(Pomander x) => Fresh(x) && (!hardSet || p.Count(x) > 1);

        // ------------------------------------------------------------ big pulls and emergencies
        var bigPull = c.TankPacks ? c.Aggro >= 5 || (c.Aggro >= 4 && c.HpRatio < 0.5f) || (c.Aggro >= 3 && c.HpRatio < 0.4f) : c.Aggro >= 3;
        if (cfg.PomanderEmergency && c.InCombat && bigPull && !p.IsBossFloor && WitchingReady())
            return (Pomander.Witching, $"{c.Aggro} enemies on us");
        if (cfg.PomanderEmergency && c.SpareWitching && WitchingReady())
            return (Pomander.Witching, $"{c.Aggro} enemies on us: one of three Witchings");
        if (cfg.PomanderEmergency && c.InCombat && c.HpRatio < c.Plan.EmergencyHp)
        {
            if (title && !c.RaisingArmed && Has(Pomander.Raising))
                return (Pomander.Raising, $"HP {c.HpRatio:P0}: a second life now");
            if (c.Aggro >= 2 && WitchingReady() && !p.IsBossFloor)
                return (Pomander.Witching, $"HP {c.HpRatio:P0} with {c.Aggro} enemies on us");
            if (!c.AllWitched && (p.IsBossFloor || c.HpRatio < 0.5f ? Fresh(Pomander.Steel) : Spare(Pomander.Steel)) && c.SteelLeft <= 0)
                return (Pomander.Steel, $"HP {c.HpRatio:P0}: harden up");
        }

        // ------------------------------------------------------------ cures
        // A trap took our weaponskills and spells: it gives both back (Enlil).
        if (c.Pacified && (c.InCombat || c.Aggro > 0) && Fresh(Pomander.Purification))
            return (Pomander.Purification, "A trap took our skills away");
        if (cfg.PomanderPurity && c.Pox && Has(Pomander.Purity))
            return (Pomander.Purity, "Pox");
        // Behind the clock with kills to go: faster attacks.
        if (title && c.InCombat && c.RageForTime && !p.IsBossFloor && !p.PassageActive && c.Aggro >= 1 && Spare(Pomander.Haste))
            return (Pomander.Haste, "the set's clock is running out: Haste for the kills");
        // Two or more on us where plain attacks hurt: a spare one, instead of losing the run with it in the bag.
        if (cfg.PomanderEmergency && title && c.InCombat && p.Floor >= 71 && !p.IsBossFloor && c.Aggro >= 2 && !c.AllWitched && Spare(Pomander.Haste))
            return (Pomander.Haste, $"{c.Aggro} enemies on us: a spare Haste");
        // The last Serenity is kept for a no-items floor.
        if (cfg.PomanderSerenity && !c.InCombat && Fresh(Pomander.Serenity) && p.Count(Pomander.Serenity) >= (p.PassageActive ? 3 : 2)
            && (c.BadEnchantment || (p.Floor > 60 && c.Gloom)))
            return (Pomander.Serenity, "Bad floor enchantment");

        // The one it started with ran out and the boss is still up.
        if (c.InCombat && p.IsBossFloor && c.BossEngaged && cfg.PomanderBuffsOnBoss && !c.AllWitched)
        {
            if (Has(Pomander.Steel) && c.SteelLeft <= 0) return (Pomander.Steel, "The boss is still up");
            if (Has(Pomander.Strength) && c.StrengthLeft <= 0) return (Pomander.Strength, "The boss is still up");
        }

        if (c.InCombat) return null;

        // The set's boss isn't pulled without one, and it stays until a KO uses it or the set ends: armed early costs nothing.
        if (cfg.PomanderRaisingOnBoss && title && !c.RaisingArmed && Fresh(Pomander.Raising))
            return (Pomander.Raising, "A second life ready");

        // ------------------------------------------------------------ boss floor, before the pull
        if (p.IsBossFloor)
        {
            if (c.BossEngaged || c.BossBuffsDone || p.Floor == 100 || !cfg.PomanderBuffsOnBoss) return null;
            // They're found often enough for every boss, all three at once (Enlil).
            if (Fresh(Pomander.Steel) && !LastsTheBoss(Pomander.Steel)) return (Pomander.Steel, "Boss ahead");
            if (Fresh(Pomander.Strength) && !LastsTheBoss(Pomander.Strength)) return (Pomander.Strength, "Boss ahead");
            // The bleed of the boss on 80 is what kills there (Maygi).
            if (p.Floor == 80 && Fresh(Pomander.Purification)) return (Pomander.Purification, "Its bleed: blocked once");
            return Fresh(Pomander.Haste) ? (Pomander.Haste, "Boss ahead") : null;
        }

        // ------------------------------------------------------------ a known killer is close
        if (c.DangerNear && title && !c.DangerBuffsDone)
        {
            bool Plenty(Pomander x) => Spare(x) && !Lasts(x) && p.Count(x) >= (p.Floor >= 71 ? 2 : 3);
            if (Plenty(Pomander.Steel)) return (Pomander.Steel, "Dangerous monster nearby");
            if (Plenty(Pomander.Strength)) return (Pomander.Strength, "Dangerous monster nearby");
        }

        // ------------------------------------------------------------ deep floors
        // From 71 plain attacks hurt: a spare one on every floor.
        if (title && p.Floor >= 71)
            foreach (var x in new[] { Pomander.Steel, Pomander.Strength })
                if (p.Count(x) >= 2 && Fresh(x) && !Lasts(x))
                    return (x, "Deep floor: a spare one for the fights");
        if (c.LastStrengthNow)
            return (Pomander.Strength, "Seven minutes left in the set: it lasts to the end");
        if (title && c.SetLate && Spare(Pomander.Strength) && !Lasts(Pomander.Strength) && p.Count(Pomander.Strength) >= 2)
            return (Pomander.Strength, "Catching up on the set clock");

        // ------------------------------------------------------------ the hoard
        if (c.HoardSensed && !c.Plan.Caution && Fresh(Pomander.Intuition))
            return (Pomander.Intuition, "The Accursed Hoard is on this floor");

        return c.FloorStartDone ? null : FloorStart(c, title, Has, Fresh);
    }

    private static (Pomander Pomander, string Why)? FloorStart(PomanderContext c, bool title, Func<Pomander, bool> has, Func<Pomander, bool> fresh)
    {
        var p = c.Palace;
        var inSet = p.Floor % 10;
        var lastOfSet = inSet == 9 || p.Floor == 98;
        if (!title)
        {
            if (!lastOfSet && fresh(Pomander.Affluence)) return (Pomander.Affluence, "More coffers on the next floor");
            return fresh(Pomander.Fortune) ? (Pomander.Fortune, "Better coffers") : null;
        }

        // The fae trap takes every action away for 30 s, and from 61 a luring trap is death: see them or switch them
        // off, spares before that. The last floor before a boss spends them too, since the boss floor has none.
        var deadly = p.Floor >= 61 || lastOfSet;
        if (p.Floor >= 31 && p.Count(Pomander.Safety) >= (deadly ? 1 : 2) && fresh(Pomander.Safety))
            return (Pomander.Safety, deadly ? "Deep floor: disarm the traps" : "Disarm the traps (a spare Safety)");
        if (p.Floor >= 31 && p.Count(Pomander.Sight) >= (deadly ? 1 : 2) && fresh(Pomander.Sight) && !c.UsedThisFloor.Contains(Pomander.Safety))
            return (Pomander.Sight, deadly ? "Deep floor: show the traps" : "Show the traps (a spare Sight)");
        // Its votive never comes on a set's ninth floor, nor on 98: from the eighth, or past 96, it would be thrown away.
        if (inSet is >= 1 and <= 7 && p.Floor <= 96 && fresh(Pomander.Devotion)
            && (p.Floor >= 91 || p.Count(Pomander.Devotion) >= 3 || c.SetLate))
            return (Pomander.Devotion, "The next floor transformed, a hit each");
        // Maygi: not past the seventh floor of a set, and not where every second counts.
        if (p.Floor < 71 && inSet is >= 1 and <= 7 && p.Count(Pomander.Intuition) >= 2 && fresh(Pomander.Intuition))
            return (Pomander.Intuition, "Look for the Accursed Hoard (a spare Intuition)");
        // The next floor holds a boss, or nothing at all. Up to 30 there's time to spare, and two wait for the
        // deep floors, where one saves the most.

        if (!lastOfSet && fresh(Pomander.Flight) && p.Floor > 30 && !c.UsedThisFloor.Contains(Pomander.Devotion)
            && (p.Floor >= 70 || p.Count(Pomander.Flight) >= 3 || c.SetLate))
            return (Pomander.Flight, "Fewer monsters on the next floor");
        if (AlterRule.Worth(p.Floor, p.Count(Pomander.Alteration), Dungeon.Current.AlteredFloors, c.SetLate, c.UsedThisFloor) && fresh(Pomander.Alteration))
            return (Pomander.Alteration, "A spare one: a room of mimics or mandragoras on the next floor");
        if (c.UsedThisFloor.Contains(Pomander.Fortune) || c.UsedThisFloor.Contains(Pomander.Affluence)) return null;
        var affluence = !lastOfSet;
        var killsHere = c.Altered || c.Plan.Clear != Learning.ClearMode.Passage || !affluence;
        if (killsHere && has(Pomander.Fortune)) return (Pomander.Fortune, "Better coffers (a floor of kills)");
        if (affluence && has(Pomander.Affluence)) return (Pomander.Affluence, "More coffers on the next floor");
        return has(Pomander.Fortune) ? (Pomander.Fortune, "Better coffers") : null;
    }
}
