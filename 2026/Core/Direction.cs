namespace AoC26.Core;

/// <summary>
/// The four steps on a grid, as points to add to a position.
/// Y grows downwards, so Up is (0, -1).
/// </summary>
public static class Direction
{
    /// <summary>One row up.</summary>
    public static readonly Point Up = new(0, -1);

    /// <summary>One row down.</summary>
    public static readonly Point Down = new(0, 1);

    /// <summary>One column to the left.</summary>
    public static readonly Point Left = new(-1, 0);

    /// <summary>One column to the right.</summary>
    public static readonly Point Right = new(1, 0);

    /// <summary>All four directions, clockwise from Up.</summary>
    public static readonly IReadOnlyList<Point> All = [Up, Right, Down, Left];

    /// <summary>
    /// Turns a direction 90° clockwise: Up, Right, Down, Left, Up.
    /// </summary>
    /// <param name="direction">The direction to turn.</param>
    /// <returns>The direction after the turn.</returns>
    public static Point TurnRight(Point direction) => new(-direction.Y, direction.X);

    /// <summary>
    /// Turns a direction 90° counter-clockwise: Up, Left, Down, Right, Up.
    /// </summary>
    /// <param name="direction">The direction to turn.</param>
    /// <returns>The direction after the turn.</returns>
    public static Point TurnLeft(Point direction) => new(direction.Y, -direction.X);
}
