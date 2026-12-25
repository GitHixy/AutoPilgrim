using System;

namespace AutoPalace.Engine;

/// <summary>
/// Eminent Grief's Spinelash (floor 99): a line 4 y wide down the arena, wherever the marked player stands. It breaks one of
/// the three windows at the back and a gargoyle comes out, unless it runs down one of the two gold lines between them.
/// </summary>
public static class SpinelashRule
{
    /// <summary>The windows are 14 y wide each, from -621 to -579. The gold lines run between them.</summary>
    private const float LeftLine = -607f, RightLine = -593f;

    /// <summary>The line's x to stand on: the closer one.</summary>
    public static float Stand(float x) => MathF.Abs(x - LeftLine) <= MathF.Abs(x - RightLine) ? LeftLine : RightLine;
}
