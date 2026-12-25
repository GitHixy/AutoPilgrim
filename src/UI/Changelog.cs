namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoPilgrim.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.0", "Pilgrim's Traverse", [
            new(NoteKind.Added, "Pilgrim's Traverse solo, floors 1 to 100, on the same core as AutoPalace, AutoOrthos and AutoHeaven."),
        ]),
    ];
}
