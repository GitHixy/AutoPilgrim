using System.Linq;
using System;
using AutoPalace.Dungeons;
using AutoPalace.Engine;
using AutoPalace.Game;
using AutoPalace.Learning;
using AutoPalace.Models;
using Xunit;

namespace AutoPilgrim.Tests;

/// <summary>Pilgrim's Traverse's profile: the values the rest of the plugin builds on.</summary>
public class PilgrimProfileTests
{
    private static readonly IDungeonProfile P = Dungeon.Current;

    [Fact]
    public void Identity()
    {
        Assert.Equal("AutoPilgrim", P.PluginName);
        Assert.Equal("autopilgrim", P.SiteApi);
        Assert.Equal(4u, P.DeepDungeonId);
        Assert.Equal(100, P.LastFloor);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(90, true)]
    [InlineData(99, true)]
    [InlineData(100, true)]
    [InlineData(98, false)]
    [InlineData(1, false)]
    public void BossFloors(int floor, bool boss) => Assert.Equal(boss, P.IsBossFloor(floor));

    [Theory]
    [InlineData(1u, Pomander.Safety)]
    [InlineData(11u, Pomander.Serenity)]
    [InlineData(12u, Pomander.None)]       // Rage, the Palace's
    [InlineData(14u, Pomander.Intuition)]
    [InlineData(15u, Pomander.Raising)]
    [InlineData(17u, Pomander.None)]       // Frailty, Heaven-on-High's
    [InlineData(36u, Pomander.Haste)]
    [InlineData(37u, Pomander.Purification)]
    [InlineData(38u, Pomander.Devotion)]
    public void SheetRowsAreThePomanders(uint row, Pomander item) => Assert.Equal(item, P.ItemOfRow(row));

    [Fact]
    public void SixteenDifferentItemsThatFitTheSnapshot()
    {
        Assert.Equal(16, P.Items.Distinct().Count());
        Assert.All(P.Items, i => Assert.True((int)i < PalaceSnapshot.ItemKinds));
        Assert.Contains(2014939u, P.TrapObjects); // the fae trap
    }

    [Theory]
    [InlineData("Sack of Gilded Light", true)]
    [InlineData("Sack of First Light", true)]
    [InlineData("Sack of Nuts", false)]
    [InlineData("Lantern Light", false)]
    public void TheHoardsSacks(string name, bool sack) => Assert.Equal(sack, P.IsSack(name));

    /// <summary>The sets are built to different sizes: the way to the Pylon is guessed with the floor's own.</summary>
    [Theory]
    [InlineData(1, 65f)]
    [InlineData(35, 63f)]
    [InlineData(75, 80f)]
    [InlineData(95, 56f)]
    public void TheNextRoomSouth(int floor, float away)
        => Assert.Equal(away, CairnGrid.Estimate(default, 17, 12, floor).Y);
}

/// <summary>One situation each and the pomander (or none) it should give.</summary>
public class PilgrimPolicyTests
{
    private static readonly Arm Steady = new("steady", "Level: level up, then the Pylon", ClearMode.Leveling, 0, 1);

    private static PomanderContext Ctx(int floor, params (Pomander P, int N)[] bag)
    {
        var c = new PomanderContext
        {
            Palace = new PalaceSnapshot { InPalace = true, Floor = floor },
            Config = new Configuration(),
            Kind = RunKind.Title,
            Plan = new FloorPlan(Steady, Steady.Clear, Steady.MaxPull, true, false, false, 0.45, "test"),
            HpRatio = 1f,
            FloorStartDone = true,
            BossBuffsDone = true,
            DangerBuffsDone = true,
        };
        foreach (var (p, n) in bag) c.Palace.Pomanders[(int)p] = n;
        return c;
    }

    private static PomanderContext Fight(PomanderContext c, int aggro, float hp = 1f)
    {
        c.InCombat = true;
        c.Aggro = aggro;
        c.HpRatio = hp;
        return c;
    }

    private static PomanderContext Start(PomanderContext c)
    {
        c.FloorStartDone = false;
        return c;
    }

    [Theory]
    [InlineData(250, 3, true)]    // four minutes left and three held: gone halfway through the fight
    [InlineData(450, 3, false)]
    [InlineData(300, 1, false)]
    [InlineData(200, 1, true)]
    public void SteelLastsTheWholeBoss(float left, int held, bool renewed)
    {
        var c = Ctx(10, (Pomander.Steel, held));
        c.SteelLeft = left;
        c.BossBuffsDone = false;
        Assert.Equal(renewed, Pick(c) == Pomander.Steel);
    }

    [Fact]
    public void AnotherSteelWhenTheBossOutlivesTheFirst()
    {
        var c = Fight(Ctx(10, (Pomander.Steel, 1)), 1);
        c.BossEngaged = true;
        c.UsedThisFloor.Add(Pomander.Steel);
        Assert.Equal(Pomander.Steel, Pick(c));
        c.SteelLeft = 30;
        Assert.Null(Pick(c));
    }

    private static Pomander? Pick(PomanderContext c) => PilgrimPolicy.Decide(c)?.Pomander;

    [Fact]
    public void EmptyBagGivesNothing() => Assert.Null(Pick(Ctx(15)));

    [Fact]
    public void TheBossGetsSteelStrengthAndHaste()
    {
        var c = Ctx(40, (Pomander.Steel, 1), (Pomander.Strength, 1), (Pomander.Haste, 1), (Pomander.Purification, 1));
        c.BossBuffsDone = false;
        foreach (var next in new[] { Pomander.Steel, Pomander.Strength, Pomander.Haste })
        {
            Assert.Equal(next, Pick(c));
            c.UsedThisFloor.Add(next);
        }
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(80, Pomander.Purification)]
    [InlineData(70, null)]
    public void PurificationForTheBleedOf80(int floor, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Purification, 1));
        c.BossBuffsDone = false;
        Assert.Equal(expected, Pick(c));
    }

    [Fact]
    public void PurificationGivesTheSkillsBackInAFight()
    {
        var c = Fight(Ctx(45, (Pomander.Purification, 1)), 1);
        Assert.Null(Pick(c));
        c.Pacified = true;
        Assert.Equal(Pomander.Purification, Pick(c));
    }

    [Theory]
    [InlineData(3, 2, false, true)]
    [InlineData(2, 2, false, false)] // kept for three
    [InlineData(3, 1, false, false)]
    [InlineData(3, 2, true, false)]  // a pack the tank took
    public void One_of_three_witchings_goes_on_two_monsters(int count, int aggro, bool packs, bool used)
    {
        var c = Ctx(35, (Pomander.Witching, count));
        c.InCombat = true;
        c.Aggro = aggro;
        c.TankPacks = packs;
        Assert.Equal(used ? Pomander.Witching : null, Pick(c));
    }

    [Theory]
    [InlineData(38, 400, 0, Pomander.Strength)]
    [InlineData(38, 480, 0, null)]      // the boss may still need it
    [InlineData(38, 400, 300, null)]    // one is running already
    [InlineData(40, 400, 0, null)]      // the boss floor has its own rule
    public void The_last_strength_goes_when_it_covers_the_rest_of_the_set(int floor, int setLeft, int running, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Strength, 1));
        c.SetLeft = setLeft;
        c.StrengthLeft = running;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(91, 1, false, Pomander.Devotion)]
    [InlineData(96, 1, false, Pomander.Devotion)]
    [InlineData(97, 3, true, null)]        // no votive on 98
    [InlineData(98, 3, true, null)]
    [InlineData(48, 3, true, null)]        // none on the ninth floor of a set
    [InlineData(45, 1, false, null)]
    [InlineData(45, 1, true, Pomander.Devotion)]
    [InlineData(45, 3, false, Pomander.Devotion)]
    public void DevotionOnlyWhereItsVotiveCanCome(int floor, int count, bool late, Pomander? expected)
    {
        var c = Start(Ctx(floor, (Pomander.Devotion, count)));
        c.SetLate = late;
        Assert.Equal(expected, Pick(c));
    }

    [Theory]
    [InlineData(45, false, Pomander.Raising)]
    [InlineData(65, false, Pomander.Raising)]
    [InlineData(65, true, null)]
    public void ARaisingGoesOnAsSoonAsWeHaveOne(int floor, bool armed, Pomander? expected)
    {
        var c = Ctx(floor, (Pomander.Raising, 1));
        c.RaisingArmed = armed;
        Assert.Equal(expected, Pick(c));
    }

    [Fact]
    public void ButItsUsedOnAnyFloorBeforeDying()
        => Assert.Equal(Pomander.Raising, Pick(Fight(Ctx(25, (Pomander.Raising, 1)), 1, hp: 0.3f)));

    [Theory]
    [InlineData(25, 3, null)]
    [InlineData(35, 2, null)]
    [InlineData(35, 3, Pomander.Flight)]
    [InlineData(39, 3, null)]
    [InlineData(71, 1, Pomander.Flight)]
    public void Two_flights_wait_for_the_deep_floors(int floor, int held, Pomander? expected)
        => Assert.Equal(expected, Pick(Start(Ctx(floor, (Pomander.Flight, held)))));

    [Fact]
    public void HasteWhenTheClockRunsOut()
    {
        var c = Fight(Ctx(44, (Pomander.Haste, 1)), 1);
        Assert.Null(Pick(c));
        c.RageForTime = true;
        Assert.Equal(Pomander.Haste, Pick(c));
        c.Palace.Floor = 47; // the boss's
        Assert.Null(Pick(c));
    }

    [Theory]
    [InlineData(78, 2, 2, Pomander.Haste)]
    [InlineData(78, 1, 2, null)] // the boss's
    [InlineData(72, 1, 2, Pomander.Haste)]
    [InlineData(78, 2, 1, null)]
    [InlineData(65, 2, 2, null)]
    public void A_spare_Haste_for_two_on_us_from_71(int floor, int held, int onUs, Pomander? expected)
        => Assert.Equal(expected, Pick(Fight(Ctx(floor, (Pomander.Haste, held)), onUs)));

    [Theory]
    [InlineData(5, 3, true)]
    [InlineData(9, 3, false)]  // a boss next
    [InlineData(35, 2, false)] // kept until one is spare
    [InlineData(57, 3, true)]
    [InlineData(58, 3, false)]
    [InlineData(75, 3, false)]
    public void A_spare_alteration_changes_a_room_of_the_next_floor(int floor, int count, bool used)
    {
        var c = Ctx(floor, (Pomander.Alteration, count));
        c.FloorStartDone = false;
        Assert.Equal(used, Pick(c) == Pomander.Alteration);
    }
}

public class IncenseHuntTests
{
    [Theory]
    [InlineData(5, true, 1, true)]
    [InlineData(88, true, 1, true)]
    [InlineData(88, true, 0, false)]    // three held
    [InlineData(88, false, 1, false)]
    public void SilverToTheEndWhileThereIsRoom(int floor, bool climbing, int free, bool hunting)
    {
        var p = new AutoPalace.Dungeons.PilgrimProfile();
        Assert.Equal(hunting, SilverRule.Hunting(floor, p.SilverHunt, p.StoneHunt, climbing, free));
    }
}

public class GuardedVotiveTests
{
    [Theory]
    [InlineData(1, 20, 0.7f, true)]
    [InlineData(2, 70, 0.7f, true)]
    [InlineData(3, 20, 1f, false)]
    [InlineData(0, 20, 1f, false)]
    [InlineData(1, 20, 0.6f, false)]
    [InlineData(1, 71, 0.95f, true)]
    [InlineData(2, 71, 1f, false)]
    [InlineData(1, 71, 0.8f, false)]
    public void OneOrTwoAsleepAreWorthTheFight(int guards, int floor, float hp, bool worth)
        => Assert.Equal(worth, VotiveRule.GuardsWorth(guards, floor, hp));
}

public class IncensePolicyTests
{
    private const byte Poison = IncensePolicy.Poisonfruit, Maze = IncensePolicy.Mazeroot, Bark = IncensePolicy.Barkbalm;

    private static StoneMoment On(int floor, bool boss = false, bool combat = false, int aggro = 0, float hp = 1f, bool raising = true,
        bool open = false, bool late = false, bool handled = false, bool cursed = false, int near = 3)
        => new(floor, boss, combat, aggro, hp, 0.45f, raising, open, late, handled) { Title = true, MonstersNear = near, BadEnchantment = cursed };

    private static int? Slot(byte[] stones, StoneMoment m) => IncensePolicy.Decide(stones, m)?.Slot;

    [Theory]
    [InlineData(70, 1, true, true)]
    [InlineData(70, 2, true, false)] // one of the two goes on this boss
    [InlineData(70, 0, true, false)]
    [InlineData(60, 1, true, false)]
    [InlineData(99, 1, true, false)] // this is the one
    [InlineData(70, 1, false, false)] // no title to climb for
    public void The_player_is_told_when_the_last_Barkbalm_is_held_back(int floor, int held, bool title, bool told)
    {
        byte[] stones = [held > 0 ? Bark : (byte)0, held > 1 ? Bark : (byte)0, Poison];
        var m = On(floor, boss: true) with { Title = title };
        Assert.Equal(told, IncensePolicy.Kept(stones, m) != null);
        if (told) Assert.Null(Slot(stones, m));
    }

    [Theory]
    [InlineData(85, 3, false, 2)]
    [InlineData(85, 2, false, null)]
    [InlineData(85, 2, true, 2)]    // full HP, held still by Passions' Heat with another one hitting: that ended a Paladin's climb
    [InlineData(85, 1, true, null)]
    [InlineData(79, 3, false, null)]
    public void A_crowd_past_80_gets_the_Poisonfruit_at_full_hp(int floor, int aggro, bool held, int? slot)
        => Assert.Equal(slot, Slot([3, 3, 1], On(floor, combat: true, aggro: aggro) with { HeldStill = held }));

    [Fact]
    public void Three_on_us_past_80_never_cost_the_other_incenses() => Assert.Null(Slot([3, 3, 2], On(85, combat: true, aggro: 3)));

    [Theory]
    [InlineData(3f, false, false, true)]
    [InlineData(4.5f, false, false, false)] // a wall may still be found
    [InlineData(1.9f, false, false, false)] // too late to press anything
    [InlineData(3f, true, false, false)]
    [InlineData(3f, false, true, false)]
    public void Held_in_the_open_only_without_a_wall_or_a_stun(float left, bool hiding, bool stun, bool open)
        => Assert.Equal(open, PyreticRule.InTheOpen(left, hiding, stun));

    [Theory]
    [InlineData(2.5f, 2, true)]
    [InlineData(2.5f, 1, false)]
    [InlineData(3.5f, 2, false)] // a stone first
    public void The_invulnerability_before_being_held_with_two_on_us(float left, int onUs, bool up)
        => Assert.Equal(up, PyreticRule.WorthInvuln(true, left, onUs));

    [Theory]
    [InlineData(10, 1, false, 0)]      // its adds are too much without the fairy
    [InlineData(20, 1, false, null)]
    [InlineData(20, 1, true, 0)]
    [InlineData(50, 1, false, 0)]
    [InlineData(60, 1, false, 0)]
    [InlineData(70, 1, false, null)]   // the last one is for 99
    [InlineData(80, 1, false, null)]
    [InlineData(80, 2, false, 0)]
    [InlineData(70, 1, true, null)]    // not even with the set late
    [InlineData(80, 1, true, null)]
    [InlineData(90, 1, false, null)]
    [InlineData(90, 1, true, null)]
    [InlineData(90, 2, false, 0)]
    [InlineData(99, 1, false, 0)]
    public void BarkbalmForTheBosses(int floor, int held, bool late, int? slot)
        => Assert.Equal(slot, Slot([Bark, held > 1 ? Bark : (byte)0, 0], On(floor, boss: true, late: late)));

    [Fact]
    public void NoFairyOnceTheBossIsPulled() => Assert.Null(Slot([Bark, Bark, 0], On(50, boss: true, combat: true, aggro: 1)));

    [Fact]
    public void TheLastBossGetsItsBarkbalmEvenOncePulled()
    {
        Assert.Equal(1, Slot([Poison, Bark, 0], On(99, boss: true, combat: true, aggro: 1)));
        Assert.Null(Slot([Poison, Maze, 0], On(99, boss: true, combat: true, aggro: 1)));
    }

    [Fact]
    public void MazerootAtTheLastBossWithoutABarkbalm()
    {
        Assert.Equal(1, Slot([Poison, Maze, 0], On(99, boss: true)));
        Assert.Null(Slot([Poison, Maze, 0], On(50, boss: true)));
    }

    [Fact]
    public void TheShrubletsAreFoughtWithWhatThereIs()
    {
        Assert.Equal(1, Slot([Poison, Bark, Maze], On(10, boss: true)));
        Assert.Equal(1, Slot([Poison, Maze, 0], On(10, boss: true)));
        Assert.Null(Slot([Poison, 0, 0], On(10, boss: true)));
        var fight = On(10, boss: true, combat: true, aggro: 3, hp: 0.9f);
        Assert.Null(Slot([Poison, 0, 0], fight));
        Assert.Equal(0, Slot([Poison, 0, 0], fight with { AddsEnraging = true }));
        Assert.Equal(0, Slot([Poison, 0, 0], fight with { HpRatio = 0.3f }));
        Assert.Null(Slot([Maze, 0, 0], fight with { AddsEnraging = true }));
        Assert.Null(Slot([Poison, 0, 0], On(20, boss: true, combat: true, aggro: 3, hp: 0.3f)));
    }

    [Fact]
    public void AFightAboutToBeLost()
    {
        Assert.Equal(1, Slot([Maze, Poison, 0], On(35, combat: true, aggro: 2, hp: 0.3f, raising: false)));
        Assert.Equal(0, Slot([Bark, 0, 0], On(35, combat: true, aggro: 2, hp: 0.3f, raising: false)));
        Assert.Null(Slot([Poison, 0, 0], On(35, combat: true, aggro: 2, hp: 0.3f)));
        Assert.Equal(0, Slot([Poison, 0, 0], On(75, combat: true, aggro: 2, hp: 0.3f)));
        Assert.Null(Slot([Poison, 0, 0], On(75, combat: true, aggro: 2, hp: 0.3f, handled: true)));
    }

    [Theory]
    [InlineData(60, 1, true, 0)]
    [InlineData(61, 1, true, null)]    // floor 99's
    [InlineData(93, 1, true, null)]
    [InlineData(93, 2, true, 0)]
    [InlineData(93, 1, false, 0)]      // no climb, no floor 99 to keep it for
    public void TheLastBarkbalmSavesNoFight(int floor, int held, bool title, int? slot)
        => Assert.Equal(slot, Slot([Bark, held > 1 ? Bark : (byte)0, 0], On(floor, combat: true, aggro: 2, hp: 0.1f, raising: false) with { Title = title }));

    [Fact]
    public void AnotherIncenseStillSavesTheFight()
        => Assert.Equal(1, Slot([Bark, Poison, 0], On(93, combat: true, aggro: 2, hp: 0.1f, raising: false)));

    [Theory]
    [InlineData(96, 1, true)]
    [InlineData(92, 1, false)]
    [InlineData(92, 2, true)]
    [InlineData(85, 2, false)]
    public void TheLastFloorsAreWiped(int floor, int held, bool used)
        => Assert.Equal(used, Slot([Poison, held > 1 ? Bark : (byte)0, 0], On(floor)) != null);

    [Fact]
    public void ThreeHeldLeavesOneToTheFloorButNeverTheOnlyBarkbalm()
    {
        var practice = On(25) with { Title = false };
        Assert.Equal(1, Slot([Bark, Maze, Maze], practice));
        Assert.Equal(0, Slot([Bark, Bark, Bark], practice));
        Assert.Null(Slot([Bark, Maze, 0], practice));
        Assert.Null(Slot([Bark, Maze, Maze], practice with { PassageOpen = true }));
    }

    [Fact]
    public void AClimbKeepsAllThreeUntilACofferHoldsAnother()
    {
        Assert.Null(Slot([Bark, Maze, Poison], On(25)));
        var full = On(25) with { RoomWanted = true };
        Assert.Equal(1, Slot([Poison, Maze, Bark], full));
        Assert.Equal(1, Slot([Poison, Maze, Bark], full with { MonstersNear = 0 }));
        Assert.Equal(2, Slot([Bark, Bark, Poison], full));
        Assert.Null(Slot([Bark, Bark, Bark], full));
    }

    [Fact]
    public void MazerootSkipsAFloorWithABadEnchantment()
    {
        Assert.Equal(1, Slot([Poison, Maze, 0], On(65, cursed: true)));
        Assert.Null(Slot([Poison, Maze, 0], On(45, cursed: true)));
    }

    [Theory]
    [InlineData(-610.1f, -607f)] // where the first one broke the left window
    [InlineData(-600.5f, -607f)]
    [InlineData(-598f, -593f)]
    [InlineData(-582f, -593f)]
    public void Spinelash_goes_down_the_closer_gold_line(float x, float line) => Assert.Equal(line, SpinelashRule.Stand(x));

    [Theory]
    [InlineData(3.2f, -5.6f, 3.6f, false)] // just stepped in, a rock 3 y away: the fight goes on
    [InlineData(1.4f, -0.6f, 2.6f, false)]
    [InlineData(2.9f, 3.8f, 1.5f, true)]   // where VBM still had the time and turned back
    [InlineData(-2f, -14f, 3.9f, false)]   // the farthest spot from any rock
    [InlineData(-2f, -14f, 2.3f, true)]
    public void The_quicksand_is_left_in_time(float x, float z, float left, bool go)
        => Assert.Equal(go, QuicksandRule.MustGo(new(-300 + x, -300 + z), left));

    [Fact]
    public void Out_of_the_quicksand_onto_the_nearest_rock()
        => Assert.Equal(new System.Numerics.Vector2(-292.6f, -293f), QuicksandRule.Rock(new(-295.1f, -294.5f)));

    [Fact]
    public void The_reset_line_is_counted_from_the_way_in()
    {
        string[] menu = ["Lonely Explorer", "Some Name", "Illumed Aetherpool Arm +99", "Illumed Aetherpool Armor +99",
            "Enter Pilgrim's Traverse", "Invoke the Final Verse", "Invoke the Final Verse (Quantum)", "Reset your progress",
            "Disband your fixed party", "View your scores"];
        Assert.Equal(3, EntryMenu.ResetLine(menu));
        Assert.Equal(-1, EntryMenu.ResetLine(menu[..7]));
    }

    [Theory]
    [InlineData(26, 6)]
    [InlineData(60, 6)]
    [InlineData(61, 4)]
    public void Anointed_takes_bigger_packs_and_fewer_past_60(int floor, int pack) => Assert.Equal(pack, AnointedRule.Pack(floor));

    [Theory]
    [InlineData(-2f, 0f, false)]  // still casting: it would run out before the last knockback
    [InlineData(0f, 0f, true)]
    [InlineData(0f, 3f, true)]    // the immunity up now ends too soon
    [InlineData(0f, 9f, false)]
    [InlineData(2f, 5.2f, false)] // covered to the end
    [InlineData(5f, 0f, false)]   // only the last one left at most
    public void Arms_length_covers_a_row_of_knockbacks(float sinceEnd, float immuneFor, bool press)
        => Assert.Equal(press, KnockbackStreakRule.Press(sinceEnd, immuneFor));

    // The crystals of the first Warrior to reach floor 99, and where the trails went.
    private static readonly (float X, float Z, double Seen)[] Crystals =
    [
        (-618, -288, 3.1), (-612, -294, 3.1), (-606, -300, 3.1), (-600, -306, 3.2),
        (-588, -306, 6.0), (-594, -300, 6.0), (-582, -312, 6.0), (-600, -294, 6.1),
    ];

    [Fact]
    public void Abyssal_Blaze_leaves_one_spot_alone()
    {
        var sorted = AbyssalBlazeRule.Sort(Crystals, firstAlongX: false);
        Assert.Equal(4, sorted.Count(c => c.AlongX));
        var (x, z) = AbyssalBlazeRule.Spot(sorted, -600, -308)!.Value;
        foreach (var c in sorted)
            for (var i = -10; i <= 10; i++)
            {
                var (bx, bz) = c.AlongX ? (c.X + 4f * i, c.Z) : (c.X, c.Z + 4f * i);
                Assert.True(MathF.Sqrt((bx - x) * (bx - x) + (bz - z) * (bz - z)) > 5.5f);
            }
        Assert.InRange(x, -595, -580);
        Assert.InRange(z, -289, -285);
    }

    [Fact]
    public void Crystals_seen_all_at_once_say_nothing()
        => Assert.Empty(AbyssalBlazeRule.Sort(Crystals.Select(c => (c.X, c.Z, 3.0)), firstAlongX: true));

    [Theory]
    [InlineData(Vengeance.Light, 0.76f, 0.96f, false, false, Vengeance.Dark)]  // the first Warrior there, when it died
    [InlineData(Vengeance.Light, 0.90f, 0.96f, false, false, null)]
    [InlineData(Vengeance.Dark, 0.76f, 0.70f, false, false, null)]
    [InlineData(Vengeance.Dark, 0.76f, 0.65f, false, false, Vengeance.Light)]
    [InlineData(Vengeance.Light, 0.05f, 0.10f, false, false, Vengeance.Dark)]
    [InlineData(Vengeance.Light, 0f, 0.02f, true, false, Vengeance.Dark)]
    [InlineData(Vengeance.Dark, 0.02f, 0f, false, true, Vengeance.Light)]
    [InlineData(Vengeance.None, 1f, 0.5f, false, false, null)]                 // VBM gets us the first one
    public void Both_halves_go_down_together(Vengeance now, float grief, float eater, bool griefDown, bool eaterDown, Vengeance? change)
        => Assert.Equal(change, VengeanceRule.Change(now, grief, eater, griefDown, eaterDown));

    // Where the first two landed, and the place of the twelfth. The third is the one that ended a Paladin's climb.
    [Theory]
    [InlineData(-6.1f, -3.5f, -3.5f, -6.1f, -7f, 0f)]
    [InlineData(3.5f, -6.1f, 6.1f, -3.5f, 0f, -7f)]
    [InlineData(-3.5f, 6.1f, -6.1f, 3.5f, 0f, 7f)]
    [InlineData(-3.5f, -6.1f, -6.1f, -3.5f, 0f, -7f)]
    public void Out_of_Bounds_of_Sin_over_the_last_pillars_place(float x1, float z1, float x2, float z2, float lastX, float lastZ)
    {
        var (x, z) = BoundsOfSinRule.Exit((x1, z1), (x2, z2))!.Value;
        Assert.Equal(MathF.Sign(lastX), MathF.Abs(x) < 0.1f ? 0 : MathF.Sign(x));
        Assert.Equal(MathF.Sign(lastZ), MathF.Abs(z) < 0.1f ? 0 : MathF.Sign(z));
        // Clear of the last pillar (3 y round its place) even half a yalm short, and well inside the walls.
        var far = MathF.Sqrt(x * x + z * z);
        Assert.InRange(far, 10f + 0.5f + 0.5f, 14f);
    }

    [Fact]
    public void Two_pillars_that_arent_neighbours_say_nothing() => Assert.Null(BoundsOfSinRule.Exit((-6.1f, -3.5f), (6.1f, 3.5f)));

    [Theory]
    [InlineData(6.7, 11.7, Vengeance.Light)]
    [InlineData(-0.2, 4.8, Vengeance.Light)]  // cast, not landed yet
    [InlineData(-0.6, 4.4, Vengeance.Dark)]
    [InlineData(11.7, 6.7, Vengeance.Dark)]
    [InlineData(4.4, -0.6, Vengeance.Light)]
    [InlineData(null, null, Vengeance.None)]
    [InlineData(-0.6, -5.0, Vengeance.None)]
    public void Each_Drain_Aether_with_its_own_touch(double? light, double? dark, Vengeance touch) => Assert.Equal(touch, DrainAetherRule.Touch(light, dark));

    [Fact]
    public void The_nearest_puddle_of_the_right_kind()
    {
        Assert.Equal((3.5f, -3.5f), VengeanceRule.Puddle(Vengeance.Light, 0, -4.7f));
        Assert.Equal((-3.5f, 3.5f), VengeanceRule.Puddle(Vengeance.Dark, 0, -4.7f));
    }
}
