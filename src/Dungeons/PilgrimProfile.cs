using System;
using System.Collections.Generic;
using System.Numerics;
using AutoPalace.Engine;
using AutoPalace.Game;

namespace AutoPalace.Dungeons;

/// <summary>
/// Pilgrim's Traverse: Vanthau near Wolekdorf in Il Mheg, floors ("traverse stones") 1-100 with the last boss on 99,
/// Pylon of Passage, Pilgrim's Potions, pomanders, incense and votive candelabras. Ids from the game's sheets
/// (DeepDungeon row 4, EObj, ENpc) and layout files, and VBM's Deep Dungeon module.
/// </summary>
public sealed class PilgrimProfile : IDungeonProfile
{
    public string PluginName => "AutoPilgrim";
    public string ShortCommand => "/apil";
    public string Tagline => "Pilgrim's Traverse, solo, on autopilot";
    public string SiteApi => "autopilgrim";
    public string RepoUrl => "https://github.com/GitHixy/AutoPilgrim";

    public string Name => "Pilgrim's Traverse";
    public string Inside => "Pilgrim's Traverse";
    public uint DeepDungeonId => 4;
    public int LastFloor => 100;
    public int ShortcutFloor => 21;
    public string ShortcutWords => "twenty-one";
    public (int Floor, string Title)[] Goals { get; } = [(100, "The Enlightened")];
    public string DataKey => "PilgrimsTraverse";

    // Maygi's and Enlil's handbooks: past 50 almost every marked area kills, from 61 a second monster is trouble for
    // anyone but a tank, from 71 plain attacks count and the monsters start blowing up as they die.
    public int DeepFloor => 71;
    public int GuardedGoldUpTo => 70;
    public (int From, int To) AlteredFloors => (1, 58);
    // Plain attacks double from 60 to 61 (about 10,000 to 21,000) and stay there to 99.
    public int HardAloneFrom => 61;
    public int TankAloneFrom => 71;
    public int TankCrowdsFrom => 61;
    public int PairsApartFrom => 61;
    public int AreasKillFrom => 51;

    // Forgiven Spite (72-75): both halves of its Circles of Ablution take more than a tank's whole HP.
    // Traverse Rider (81-85): Valfodr throws us into whatever the others are casting.
    // Invoked Succubus and Humbaba (84-89): one makes us stand still, the other's Bellows kills whoever does in front of it.
    public uint[] FoughtAlone { get; } = [14193, 14206, 14207, 14208];
    /// <summary>Forgiven Doubt (61-64), Concealed until it leaps at us.</summary>
    public uint[] HiddenUntilNear { get; } = [14187];
    public (uint Monster, uint Cast) KnockbackStreak => (14206, 43319);

    // The Ornamental Leafman's shrublets: half a second after its Leafmash, each hits every 1.8 s for up to a quarter of
    // a tank's HP, and stuns.
    public uint AddsEnrageAfter(int floor) => floor == 10 ? 44055u : 0u;

    // Titania and Feo Ul, out of the incenses.
    public uint[] Allies { get; } = [14268, 14269];

    // Floor 1 starts at 91, the dungeon syncs to 100.
    public int LevelCap => 100;
    public int WantedLevel(int floor) => Math.Min(100, 91 + (floor + 2) / 3);

    // A boss every ten floors to 90, then the last one on 99: 100 is the way out.
    public bool IsBossFloor(int floor) => floor > 0 && floor % 10 == 0 || floor == 99;
    public int Bracket(int floor) => floor <= 0 ? 0 : Math.Clamp((floor - 1) / 10, 0, 9);

    public string EntryPlace => "Wolekdorf";
    public ushort EntryTerritory => 816;   // Il Mheg
    // The Final Verse and its Quantum: the last boss alone, from the second line of Vanthau's menu.
    public uint[] Trials { get; } = [1333, 1311];
    public int? DeleteSaveLine => null;
    public uint EntryAetheryte => 146;     // Wolekdorf
    public uint EntryNpc => 1054942;
    public string EntryNpcName => "Vanthau";
    public Vector3 EntryNpcPosition => new(424.12f, 89.43f, -772.25f);

    public uint AppraiserNpc => 1054943;
    public string AppraiserName => "Tyr Marn";
    public Vector3 AppraiserPosition => new(422.37f, 89.49f, -778.91f);
    // "Sack of Silvered Light", Gilded, Platinum and First.
    public string SackSuffix => " Light";
    public bool IsSack(string name) => name.StartsWith("Sack of ", StringComparison.OrdinalIgnoreCase)
                                       && name.EndsWith(SackSuffix, StringComparison.OrdinalIgnoreCase);

    public uint PassageObject => 2014756;  // Pylon of Passage
    public string PassageName => "Pylon";
    public Vector2 RoomPitch => RoomPitchAt(1);
    // Measured between the corridors' ends in the game's layouts: each stretch is built to its own size.
    public Vector2 RoomPitchAt(int floor) => floor switch
    {
        <= 20 => new(65f, 65f),
        <= 40 => new(63f, 63f),
        <= 80 => new(80f, 80f),
        _ => new(64f, 56f),
    };
    public uint BossExitObject => 2014755; // Altar of Return
    // The dungeon's last floor is one way down to the exit.
    public Vector3 LastFloorEnd => new(0f, -700f, 2.5f);
    public uint LobbyExitObject => 2014757;
    public uint SilverCoffer => 2007357;
    public uint GoldCoffer => 2007358;
    public uint HoardObject => 2007542;
    // The Palace's five (the landmine first) and the fae trap, which takes every action away for 30 s.
    public uint[] TrapObjects { get; } = [2007182, 2007183, 2007184, 2007185, 2007186, 2014939];
    public IReadOnlyDictionary<uint, BossPush> BossPushes { get; } = new Dictionary<uint, BossPush>();

    public uint PotionItem => 47102;
    public string PotionName => "Pilgrim's Potion";
    // Ose Wyd runs the exchange from a talk script: its shop has no name of its own.
    public string PotionMenuEntry => "Exchange artifacts";
    // Twenty for one Illumed Aetherpool Glass, bought; from 71 no more of them turn up.
    public (int WarnBelow, int Required, int BuyUpTo) PotionDefaults => (20, 0, 60);
    public bool PotionsDrop => false;
    /// <summary>The Traverse Gnoll's Maul (81-83) kills from full HP: the interrupt must not be gone on a Void Blizzard.</summary>
    public bool KeepInterrupt => true;
    public bool SilverHoldsStones => true;
    public bool StoneIsSpare(byte stone) => stone is IncensePolicy.Mazeroot or IncensePolicy.Poisonfruit;
    // Enlil: coffers raise the aetherpool up to 70, and from 71 no more. Past 60 only for the incense.
    public (int From, int To) SilverHunt => (31, 60);

    /// <summary>
    /// Silver for the incense in it, while there's room: the first Warrior on 99 had none left. The deep floors too, where 71-90
    /// gave one in 8 floors and 1-70 one in 4: only those with nobody asleep around them nor on the way, and HP nearly full.
    /// </summary>
    public (int From, int To) StoneHunt => (1, 98);
    public uint VotiveObject => 2014759;
    // DeepDungeon4GimmickEffect's rows. Only the last three are bad, and only from 31 (Maygi, Enlil).
    public IReadOnlyDictionary<int, VotiveEffect> VotiveEffects { get; } = new Dictionary<int, VotiveEffect>
    {
        [1] = new("Mudball", "we roll over the monsters, a hit each"),
        [2] = new("Bomb", "we blow the monsters up, a hit each, with twice the HP"),
        [3] = new("Anointed", "a regen for our whole HP"),
        [4] = new("Mortific", "30% more damage dealt and taken, and our hits heal us"),
        [5] = new("Recitation", "abilities come back twice as fast"),
        [6] = new("Swift", "we run much faster"),
        [7] = new("Frailty", "the monsters deal 30% less damage and take 30% more"),
        [8] = new("Gloom", "faster and stronger monsters, until a Serenity or a Mazeroot", true),
        [9] = new("Traps", "a trap in every room", true),
        [10] = new("No map", "the map is hidden, until a Sight or a Mazeroot", true),
    };
    public int PotionsSoonerFrom => 61;
    public uint InstantPotionItem => 47701;
    public string InstantPotionName => "Ultra-Potion";

    // DeepDungeon row 4's sixteen slots: the Palace's without its transformations, and three of its own.
    public Pomander[] Items { get; } =
    [
        Pomander.Safety, Pomander.Sight, Pomander.Strength, Pomander.Steel, Pomander.Affluence, Pomander.Flight,
        Pomander.Alteration, Pomander.Purity, Pomander.Fortune, Pomander.Witching, Pomander.Serenity,
        Pomander.Haste, Pomander.Purification, Pomander.Intuition, Pomander.Raising, Pomander.Devotion,
    ];

    // The mudball and the bomb come from a votive candelabra, not from a pomander (Ids.VotiveForm).
    public Pomander[] Transformations { get; } = [];
    public Pomander? KillTransformation => null;

    public Pomander ItemOfRow(uint row) => row switch
    {
        >= 1 and <= 11 => (Pomander)row,
        14 => Pomander.Intuition,
        15 => Pomander.Raising,
        36 => Pomander.Haste,
        37 => Pomander.Purification,
        38 => Pomander.Devotion,
        _ => Pomander.None,
    };

    public string ItemName(Pomander item) => item == Pomander.None ? "none" : $"Pomander of {item}";

    public string StoneWord => "incense";
    public bool StoneClears(byte stone) => stone == IncensePolicy.Poisonfruit;
    public bool StoneShowsTraps(byte stone) => stone == IncensePolicy.Mazeroot;
    public (string Name, string What) Stone(byte stone) => stone switch
    {
        IncensePolicy.Poisonfruit => ("Poisonfruit", "kills every monster on the floor, and nothing can hurt us meanwhile"),
        IncensePolicy.Mazeroot => ("Mazeroot", "opens the Pylon, shows the floor, lifts its enchantments, and a fairy fights beside us"),
        IncensePolicy.Barkbalm => ("Barkbalm", "doubles our HP, and a fairy fights beside us: the one for bosses"),
        _ => ($"Incense {stone}", "helps on one floor"),
    };

    public (int Floor, string Name)[] Bosses { get; } =
    [
        (10, "Ornamental Leafman"), (20, "Forgiven Emulation"), (30, "Forgiven Treachery"), (40, "Forgiven Naivety"),
        (50, "Ogbunabali"), (60, "Ancestral Maliktender"), (70, "Forgiven Zeal"), (80, "Forgiven Profanity"),
        (90, "Malacoda"), (99, "Eminent Grief"),
    ];
}
