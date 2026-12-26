namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoPilgrim.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.2", "Better footwork, fewer lost coffers", [
            new(NoteKind.Fixed, "Traverse Antlion (floors 47-49): the bot stays out of the way when its charge comes back."),
            new(NoteKind.Improved, "Traverse Tolba (floors 43-46): fought one at a time and from range, up close only while it casts or is witched."),
            new(NoteKind.Improved, "Tanks pull bigger packs while the anointed buff heals them."),
            new(NoteKind.Fixed, "Some cone attacks were taken for blasts all around: the bot now gets behind them."),
            new(NoteKind.Fixed, "The end of a run: the last floor counts as cleared as soon as its exit is used, and the duty is never left while the next floor is still loading."),
            new(NoteKind.Improved, "After the boss of floor 99 the bot looks harder for the way on to 100, where the run is completed."),
            new(NoteKind.Fixed, "A cone and a wide blast cast at the same time: the bot walks once to a spot safe from both, instead of turning back and forth between the two."),
            new(NoteKind.Fixed, "Coffers: some were given up without even a look, after another one couldn't be reached. Each coffer now gets its own try."),
            new(NoteKind.Improved, "A coffer waiting for a pomander to be used is opened before stopping to eat, and an empty room is left at once."),
            new(NoteKind.Improved, "Attacks that hit one half of the room and then the other: the bot takes the free side and crosses over for the second half."),
            new(NoteKind.Fixed, "Where the walking map has a gap, the bot walks straight on past it instead of standing there."),
        ]),
        new("0.1.1", "Tell us what went wrong", [
            new(NoteKind.Added, "\"Report a bug\", in the overlay and in Diagnostics: tell us what went wrong without leaving the game. The plugin's log goes with it unless you leave it out, without your character's name. Every report is read."),
            new(NoteKind.Improved, "Tomestones: if Knightshopper hasn't been told to buy for this plugin, the settings and the start of a run say so and show where to allow it."),
        ]),
        new("0.1.0", "Pilgrim's Traverse", [
            new(NoteKind.Added, "Pilgrim's Traverse solo, floors 1 to 100, on the same core as AutoPalace, AutoOrthos and AutoHeaven."),
            new(NoteKind.Added, "Vanthau's menus, save slots, every floor and boss, and the trip back for the next set, with one button. A finished save is reset on its own."),
            new(NoteKind.Added, "Its own rules for pomanders and incense, used where they decide a fight and not just to empty a slot."),
            new(NoteKind.Added, "Votive candelabras: when the way is safe, the bot walks up to one and lights it for the next floor. The overlay shows the effect."),
            new(NoteKind.Added, "Pilgrim's Potions bought from Ose Wyd between sets when fewer than 20 are left, and Ultra-Potions drunk as they drop."),
        ]),
    ];
}
