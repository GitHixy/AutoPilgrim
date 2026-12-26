namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoPilgrim.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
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
