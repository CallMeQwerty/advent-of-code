using System.Globalization;

namespace AoC26.Core;

/// <summary>
/// Ways of turning puzzle input text into something a solution can work with.
/// Add a method here whenever a puzzle needs a new shape.
/// </summary>
public static class InputParsing
{
    /// <summary>
    /// Splits the input into lines. Windows and Unix line endings both work and the trailing empty line is dropped.
    /// </summary>
    /// <param name="input">The input text.</param>
    /// <returns>One string per line. Empty lines inside the input are kept.</returns>
    public static List<string> Lines(this string input)
    {
        var text = input.ReplaceLineEndings("\n").TrimEnd('\n');

        if (text.Length == 0) return [];

        return [.. text.Split('\n')];
    }

    /// <summary>
    /// Splits the input into lines and parses every line to the given type.
    /// </summary>
    /// <typeparam name="T">The type of one line, e.g. long, int or ulong.</typeparam>
    /// <param name="input">The input text.</param>
    /// <returns>One parsed value per line.</returns>
    /// <exception cref="FormatException">Thrown if a line cannot be parsed to the given type.</exception>
    public static List<T> Lines<T>(this string input) where T : IParsable<T>
    {
        return [.. input.Lines().Select(line => T.Parse(line, CultureInfo.InvariantCulture))];
    }

    /// <summary>
    /// Splits a one-line input into its characters. The trailing line ending is dropped.
    /// </summary>
    /// <param name="input">The input text, a single line.</param>
    /// <returns>One char per character of the line, in order.</returns>
    public static List<char> Chars(this string input)
    {
        return [.. input.TrimEnd('\r', '\n')];
    }

    /// <summary>
    /// Reads the input as a rectangular grid of characters, one row per line.
    /// </summary>
    /// <param name="input">The input text.</param>
    /// <returns>The grid, with (0, 0) at the top left corner.</returns>
    /// <exception cref="ArgumentException">Thrown if the lines are not all the same length.</exception>
    public static Grid Grid(this string input)
    {
        return new Grid(input.Lines());
    }
}
