using System;
using AutoPalace.Game;
using Dalamud.Game.ClientState.Objects.Types;

namespace AutoPalace.Engine;

/// <summary>Pilgrim's Traverse's part of the runner (the contract is the core's Runner.Contract).</summary>
public sealed unsafe partial class Runner
{
    // The ten bosses are VBM's (it has a module for each): nothing of our own on top yet.
    private partial void FightBoss(DateTime now) { }

    private partial void EndBossTactics() { }

    // The votive candelabras are VBM's too: it lights every one it passes and plays the mudball and the bomb.
    private partial void DungeonMobsFirst(DateTime now) { }

    private partial void DungeonMobsLate(DateTime now) { }

    // No monster here has a sting that repeats on a timer.
    private static partial bool IsRepeatingStinger(IBattleNpc n) => false;

    private partial (Pomander Pomander, string Why)? DecidePomander(PomanderContext c) => PilgrimPolicy.Decide(c);

    private partial (int Slot, string Why)? DecideStone(StoneMoment m) => IncensePolicy.Decide(Snap.Stones, m);

    private partial SkillTimer? DungeonSkillTimer(IBattleNpc n, double secondsInFight, bool witched) => null;

    // The dangerous ones are the bestiary's, played safe like anywhere else: none is beyond every job.
    private static partial bool NeverWake(IBattleNpc n) => false;

    private partial bool NeverWakeHandled => false;

    private partial string? DungeonMovementHold() => null;

    private partial bool DungeonHoldsFocus() => false;

    private partial void ResetDungeonFloor() { }
}
