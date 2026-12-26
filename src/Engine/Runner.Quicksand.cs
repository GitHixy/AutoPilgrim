using System;
using System.Linq;
using System.Numerics;
using AutoPalace.Game;

namespace AutoPalace.Engine;

/// <summary>
/// Ogbunabali on 50. VBM knows its rocks, but changes its mind on which one while the boss chases us, and can turn back
/// from the edge of one with a second left.
/// </summary>
public sealed unsafe partial class Runner
{
    private const uint SixFulmsUnder = 567;

    private bool sandHeld;
    private Vector2 sandRock;

    private void OutOfQuicksand()
    {
        var player = GameActions.Player;
        var sinking = player?.StatusList.FirstOrDefault(s => s.StatusId == SixFulmsUnder);
        if (player == null || sinking == null || GameActions.IsDead || Halted)
        {
            EndQuicksand();
            return;
        }

        var me = new Vector2(player.Position.X, player.Position.Z);
        if (!sandHeld)
        {
            // Just gained, it has no time on it yet.
            if (sinking.RemainingTime <= 0 || !QuicksandRule.MustGo(me, sinking.RemainingTime)) return;
            sandHeld = true;
            sandRock = QuicksandRule.Rock(me);
            Vbm.Set("AIConfig", "ForbidMovement", "true");
            Vbm.HoldStill(Config.VbmPreset);
            Navmesh.Stop();
            Note($"Floor {floor}: {sinking.RemainingTime:F1} s before the quicksand kills, onto the nearest rock ({Vector2.Distance(me, sandRock):F0} y).");
        }
        ownBossMoveUntil = DateTime.UtcNow.AddSeconds(1);
        if (!Navmesh.Busy && Vector2.Distance(me, sandRock) > 0.3f)
            Navmesh.Follow([player.Position, new(sandRock.X, player.Position.Y, sandRock.Y)]);
    }

    private void EndQuicksand()
    {
        if (!sandHeld) return;
        sandHeld = false;
        ownBossMoveUntil = DateTime.MinValue;
        Navmesh.Stop();
        // A dodge took over: VBM's hold is its own now.
        if (dodgeHeld) return;
        Vbm.LetWalk();
        if (!Halted) Vbm.Set("AIConfig", "ForbidMovement", "false");
    }
}
