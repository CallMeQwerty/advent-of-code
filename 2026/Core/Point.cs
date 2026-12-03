namespace AoC26.Core;

/// <summary>
/// A position on a grid, or a step between two positions.
/// X is the column and grows to the right, Y is the row and grows downwards, as the input lines do.
/// </summary>
/// <param name="X">The column.</param>
/// <param name="Y">The row.</param>
public readonly record struct Point(int X, int Y)
{
    /// <summary>
    /// Moves a position by a step, e.g. <c>position + Direction.Up</c>.
    /// </summary>
    /// <param name="a">The position.</param>
    /// <param name="b">The step.</param>
    /// <returns>The position after the step.</returns>
    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);

    /// <summary>
    /// The step that leads from <paramref name="b"/> to <paramref name="a"/>.
    /// </summary>
    /// <param name="a">Where the step ends.</param>
    /// <param name="b">Where the step starts.</param>
    /// <returns>The difference of the two points.</returns>
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);

    /// <summary>
    /// Writes the point as (X, Y), e.g. for debug output.
    /// </summary>
    /// <returns>The point as text.</returns>
    public override string ToString() => $"({X}, {Y})";
}
