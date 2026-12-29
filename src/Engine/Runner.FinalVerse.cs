using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AutoPalace.Game;
using Dalamud.Game.ClientState.Objects.Types;

namespace AutoPalace.Engine;

/// <summary>Eminent Grief and Devoured Eater on 99. VBM dodges their Spinelash but doesn't mind what it breaks.</summary>
public sealed unsafe partial class Runner
{
    // Recorded: the boss's cast, the marker 2 s later, and the line set where we stand 6.4 s after the cast began.
    private const uint SpinelashMark = 44085, SpinelashStrike = 44086;
    private const double SpinelashWithin = 8;

    private DateTime spinelashAt = DateTime.MinValue;
    private bool spinelashHeld;

    private void AimSpinelash(DateTime now)
    {
        var player = GameActions.Player;
        var casts = Plugin.ObjectTable.OfType<IBattleNpc>().Where(n => n.IsCasting).Select(n => n.CastActionId).ToList();
        if (casts.Contains(SpinelashMark) && now - spinelashAt > TimeSpan.FromSeconds(SpinelashWithin)) spinelashAt = now;
        // Set: from here it's a line to step out of, and VBM does.
        if (casts.Contains(SpinelashStrike)) spinelashAt = DateTime.MinValue;
        if (player == null || now - spinelashAt > TimeSpan.FromSeconds(SpinelashWithin) || GameActions.IsDead || Halted || dodgeHeld)
        {
            EndSpinelash();
            return;
        }

        var at = player.Position;
        var line = SpinelashRule.Stand(at.X);
        if (!spinelashHeld)
        {
            spinelashHeld = true;
            Vbm.Set("AIConfig", "ForbidMovement", "true");
            Note($"Floor {floor}: Spinelash, onto the gold line so it breaks no window ({MathF.Abs(at.X - line):F0} y).");
        }
        if (MathF.Abs(at.X - line) < 0.4f)
        {
            if (Navmesh.Busy) Navmesh.Stop();
        }
        else if (!Navmesh.Busy) BossMoveTo(at with { X = line });
    }

    // Recorded: the crystals from 3 s after the cast on, all eight blowing up together over half a minute later, 6.7 s after
    // their own casts begin, and the last explosion of the trails 9.5 s after that.
    private const uint BlazeAlongX = 44074, BlazeAcross = 44075, BlazeStarts = 44079, BoundsOfSin = 44082, BlazeCrystal = 0x1EBE70;
    private const double BlazeLasts = 16.5;

    private readonly Dictionary<ulong, (float X, float Z, double Seen)> crystals = [];
    private bool blazeAlongX;
    private DateTime blazeCastAt = DateTime.MinValue, blazeStartedAt = DateTime.MinValue;
    private Vector3? blazeSpot;
    private bool blazeHeld;

    /// <summary>To the spot none of the explosion trails ever reaches, and there until they're over.</summary>
    private void OutOfTheBlaze(DateTime now)
    {
        var player = GameActions.Player;
        var casts = Plugin.ObjectTable.OfType<IBattleNpc>().Where(n => n.IsCasting).Select(n => n.CastActionId).ToHashSet();
        if ((casts.Contains(BlazeAlongX) || casts.Contains(BlazeAcross)) && now - blazeCastAt > TimeSpan.FromSeconds(10))
        {
            blazeCastAt = now;
            blazeAlongX = casts.Contains(BlazeAlongX);
            crystals.Clear();
        }
        if (blazeCastAt != DateTime.MinValue && !casts.Contains(BlazeStarts))
            foreach (var o in Plugin.ObjectTable.Where(o => o.BaseId == BlazeCrystal))
                crystals.TryAdd(o.GameObjectId, (o.Position.X, o.Position.Z, (now - blazeCastAt).TotalSeconds));
        if (player == null) return;

        if (casts.Contains(BlazeStarts) && now - blazeStartedAt > TimeSpan.FromSeconds(BlazeLasts + 5))
        {
            blazeStartedAt = now;
            var sorted = AbyssalBlazeRule.Sort(crystals.Values, blazeAlongX);
            blazeSpot = AbyssalBlazeRule.Spot(sorted, player.Position.X, player.Position.Z) is { } s ? player.Position with { X = s.X, Z = s.Z } : null;
            Plugin.Log.Debug("Floor {Floor}: Abyssal Blaze, first lot along the arena {Along}: {Crystals}", floor, blazeAlongX,
                string.Join(" ", crystals.Values.OrderBy(c => c.Seen).Select(c => $"{c.X:F0},{c.Z:F0}@{c.Seen:F1}")));
            Note(blazeSpot is { } spot
                ? $"Floor {floor}: Abyssal Blaze, to the spot no explosion reaches ({GameActions.FlatDistance(player.Position, spot):F0} y)."
                : $"Floor {floor}: Abyssal Blaze, no spot out of every explosion found ({crystals.Count} crystals), dodging as it comes.");
        }
        // Anything else being cast on the way or on the spot is VBM's to dodge. Bounds of Sin takes the whole arena, wherever we are.
        if (blazeSpot is not { } goal || now - blazeStartedAt > TimeSpan.FromSeconds(BlazeLasts) || GameActions.IsDead || Halted || dodgeHeld || spinelashHeld
            || Plugin.ObjectTable.OfType<IBattleNpc>().Any(n => GameActions.IsEnemy(n) && n.IsCasting && n.CastActionId is not (BlazeStarts or BoundsOfSin)
                                                                && AreaOf(n) is { } zone && !zone.Safe(player.Position)))
        {
            EndBlaze();
            return;
        }
        if (!blazeHeld)
        {
            blazeHeld = true;
            Vbm.Set("AIConfig", "ForbidMovement", "true");
            Navmesh.Stop();
        }
        if (GameActions.FlatDistance(player.Position, goal) < 0.4f)
        {
            if (Navmesh.Busy) Navmesh.Stop();
        }
        else if (!Navmesh.Busy) BossMoveTo(goal);
    }

    private void EndBlaze()
    {
        if (!blazeHeld) return;
        blazeHeld = false;
        Navmesh.Stop();
        if (!Halted && !dodgeHeld && !spinelashHeld) Vbm.Set("AIConfig", "ForbidMovement", "false");
    }

    private const uint EminentGrief = 0x48EA, DevouredEater = 0x48EB, LightVengeance = 4560, DarkVengeance = 4559, Chains = 4562;

    private bool puddleHeld;
    private DateTime puddleSince = DateTime.MinValue, puddleNext = DateTime.MinValue, busyAt = DateTime.MinValue, boundsAt = DateTime.MinValue;

    // From the pull's cast to the blast in the middle, with the pillars closing in: the way out is VBM's.
    private const double BoundsLast = 17;

    /// <summary>Both have to go down together: over to the other's puddle between their attacks.</summary>
    private void KeepThemEven(DateTime now)
    {
        var all = Plugin.ObjectTable.OfType<IBattleNpc>().ToList();
        // Their plain attacks are short casts of nothing but helpers; anything else means there's something to dodge.
        if (all.Any(n => n.IsCasting && n.CastActionId is not (44096 or 44802 or 44813 or 44820) && GameActions.IsEnemy(n))) busyAt = now;
        if (all.Any(n => n.IsCasting && n.CastActionId == BoundsOfSin)) boundsAt = now;
        var player = GameActions.Player;
        if (player == null || GameActions.IsDead || Halted || dodgeHeld || spinelashHeld || blazeHeld || now - busyAt < TimeSpan.FromSeconds(1) || now - boundsAt < TimeSpan.FromSeconds(BoundsLast)
            || now - spinelashAt < TimeSpan.FromSeconds(SpinelashWithin) || now < puddleNext || GameActions.HasStatus(Chains)
            || all.FirstOrDefault(n => n.BaseId == EminentGrief) is not { MaxHp: > 0 } grief || all.FirstOrDefault(n => n.BaseId == DevouredEater) is not { MaxHp: > 0 } eater
            || VengeanceRule.Change(GameActions.HasStatus(LightVengeance) ? Vengeance.Light : GameActions.HasStatus(DarkVengeance) ? Vengeance.Dark : Vengeance.None,
                (float)grief.CurrentHp / grief.MaxHp, (float)eater.CurrentHp / eater.MaxHp, grief.CurrentHp <= 1, eater.CurrentHp <= 1) is not { } wanted)
        {
            EndPuddle();
            return;
        }
        if (!puddleHeld)
        {
            puddleHeld = true;
            puddleSince = now;
            Vbm.Set("AIConfig", "ForbidMovement", "true");
            Navmesh.Stop();
            Note($"Floor {floor}: Eminent Grief at {100f * grief.CurrentHp / grief.MaxHp:F0}%, Devoured Eater at {100f * eater.CurrentHp / eater.MaxHp:F0}%: to a {(wanted == Vengeance.Light ? "light" : "dark")} puddle, for the other one.");
        }
        // Not where we took it to be: a while in VBM's hands before the next try.
        if (now - puddleSince > TimeSpan.FromSeconds(7))
        {
            puddleNext = now + TimeSpan.FromSeconds(8);
            Plugin.Log.Debug("Floor {Floor}: no {Wanted} from the puddle at {At}", floor, wanted, player.Position);
            EndPuddle();
            return;
        }
        var (x, z) = VengeanceRule.Puddle(wanted, player.Position.X + 600f, player.Position.Z + 300f);
        var goal = player.Position with { X = x - 600f, Z = z - 300f };
        if (GameActions.FlatDistance(player.Position, goal) > 0.4f && !Navmesh.Busy) BossMoveTo(goal);
    }

    private const uint Vodoriga = 0x48EC;

    private ulong vodorigaId;
    private bool vodorigaHeld;

    /// <summary>What comes out of a broken window dies first: its Terror Eye lands while Bounds of Sin holds us, and VBM stays on the boss.</summary>
    private void VodorigaFirst()
    {
        var player = GameActions.Player;
        var up = player == null || GameActions.IsDead || Halted ? []
            : Plugin.ObjectTable.OfType<IBattleNpc>().Where(n => n.BaseId == Vodoriga && !n.IsDead && n.IsTargetable && n.CurrentHp > 0).ToList();
        if (up.Count == 0)
        {
            EndVodoriga();
            return;
        }
        var add = up.FirstOrDefault(n => n.GameObjectId == vodorigaId) ?? up.MinBy(n => GameActions.FlatDistance(n.Position, player!.Position))!;
        if (!vodorigaHeld)
        {
            vodorigaHeld = true;
            if (!focusForced) SetFocus(true);
        }
        if (vodorigaId != add.GameObjectId)
        {
            vodorigaId = add.GameObjectId;
            Note($"Floor {floor}: {add.En()} up, killing it first.");
        }
        if (Plugin.TargetManager.Target?.GameObjectId != add.GameObjectId) Plugin.TargetManager.Target = add;
    }

    private void EndVodoriga()
    {
        if (!vodorigaHeld) return;
        vodorigaHeld = false;
        vodorigaId = 0;
        if (!focusForced) SetFocus(false);
    }

    private void EndPuddle()
    {
        if (!puddleHeld) return;
        puddleHeld = false;
        Navmesh.Stop();
        if (!Halted && !dodgeHeld && !spinelashHeld && !blazeHeld) Vbm.Set("AIConfig", "ForbidMovement", "false");
    }

    private void EndSpinelash()
    {
        if (!spinelashHeld) return;
        spinelashHeld = false;
        Navmesh.Stop();
        if (!Halted && !dodgeHeld) Vbm.Set("AIConfig", "ForbidMovement", "false");
    }
}
