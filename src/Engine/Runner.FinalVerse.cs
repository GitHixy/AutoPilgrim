using System;
using System.Linq;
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

    private void EndSpinelash()
    {
        if (!spinelashHeld) return;
        spinelashHeld = false;
        Navmesh.Stop();
        if (!Halted && !dodgeHeld) Vbm.Set("AIConfig", "ForbidMovement", "false");
    }
}
