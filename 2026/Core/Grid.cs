namespace AoC26.Core;

/// <summary>
/// A rectangular grid of characters, read from the input row by row.
/// Positions are <see cref="Point"/>s with (0, 0) at the top left corner.
/// </summary>
public class Grid
{
    private readonly char[,] _cells;

    /// <summary>
    /// Builds a grid from lines of equal length.
    /// </summary>
    /// <param name="lines">One string per row, top to bottom.</param>
    /// <exception cref="ArgumentException">Thrown if the lines are not all the same length.</exception>
    public Grid(IReadOnlyList<string> lines)
    {
        Height = lines.Count;
        Width = Height == 0 ? 0 : lines[0].Length;
        _cells = new char[Height, Width];

        for (var y = 0; y < Height; y++)
        {
            if (lines[y].Length != Width)
            {
                throw new ArgumentException($"Row {y} has {lines[y].Length} characters, expected {Width}.", nameof(lines));
            }

            for (var x = 0; x < Width; x++)
            {
                _cells[y, x] = lines[y][x];
            }
        }
    }

    /// <summary>
    /// The number of columns.
    /// </summary>
    public int Width { get; }

    /// <summary>
    /// The number of rows.
    /// </summary>
    public int Height { get; }

    /// <summary>
    /// The character at a position. Use <see cref="Contains"/> first when the position may be outside the grid.
    /// </summary>
    /// <param name="point">The position.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown if the position is outside the grid.</exception>
    public char this[Point point]
    {
        get => _cells[point.Y, point.X];
        set => _cells[point.Y, point.X] = value;
    }

    /// <summary>
    /// Tells whether a position is inside the grid.
    /// </summary>
    /// <param name="point">The position.</param>
    /// <returns>True if the position is inside the grid.</returns>
    public bool Contains(Point point)
    {
        return point.X >= 0 && point.X < Width && point.Y >= 0 && point.Y < Height;
    }

    /// <summary>
    /// Tells whether a position is inside the grid and holds a character.
    /// </summary>
    /// <param name="point">The position, which may be outside the grid.</param>
    /// <param name="value">The character to compare with.</param>
    /// <returns>True if the position is inside the grid and holds <paramref name="value"/>.</returns>
    public bool Is(Point point, char value)
    {
        return Contains(point) && this[point] == value;
    }

    /// <summary>
    /// Finds the first position holding a character, reading row by row from the top left.
    /// </summary>
    /// <param name="value">The character to look for.</param>
    /// <returns>The position of the first match.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the character is not in the grid.</exception>
    public Point Find(char value)
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (_cells[y, x] == value) return new Point(x, y);
            }
        }

        throw new InvalidOperationException($"'{value}' is not in the grid.");
    }

    /// <summary>
    /// Finds every position holding a character, in reading order: row by row from the top left.
    /// </summary>
    /// <param name="value">The character to look for.</param>
    /// <returns>The positions of all matches, empty if there are none.</returns>
    public List<Point> FindAll(char value)
    {
        List<Point> found = [];

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (_cells[y, x] == value) found.Add(new Point(x, y));
            }
        }

        return found;
    }
}
