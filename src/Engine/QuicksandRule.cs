using System.Linq;
using System.Numerics;

namespace AutoPalace.Engine;

/// <summary>Ogbunabali's quicksand (floor 50): whoever is still in it when Six Fulms Under runs out drowns, at any HP.</summary>
public static class QuicksandRule
{
    private const float Speed = 5f; // measured 5.2 to 6.4 y/s in the sand
    private const float Margin = 0.5f;

    private static readonly Vector2 Centre = new(-300, -300);

    /// <summary>The middle of each rock, from the centre of the arena. About 1.3 y around each is solid.</summary>
    private static readonly Vector2[] Rocks =
        [new(-8.7f, -7.8f), new(6.4f, -9.7f), new(0.1f, -4.8f), new(-7.9f, 1.2f), new(12.1f, -0.7f), new(-3f, 9.9f), new(7.4f, 7f)];

    public static Vector2 Rock(Vector2 me) => Centre + Rocks.MinBy(r => Vector2.DistanceSquared(Centre + r, me));

    /// <summary>What's left is just enough to get there.</summary>
    public static bool MustGo(Vector2 me, float secondsLeft) => secondsLeft <= Vector2.Distance(me, Rock(me)) / Speed + Margin;
}
