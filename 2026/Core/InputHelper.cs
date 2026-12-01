namespace AoC26.Core;

/// <summary>
/// Provides helper methods for reading Advent of Code input files.
/// </summary>
public class InputHelper
{
    /// <summary>
    /// Reads the input file for the specified Advent of Code day and returns its contents as a string.
    /// </summary>
    /// <param name="day">The day number for which to read the input file. Must be a positive integer corresponding to an existing input file (e.g., 1 for day01.txt).</param>
    /// <returns>A string containing the contents of the input file for the specified day.</returns>
    /// <exception cref="FileNotFoundException">Thrown if the input file for the specified day does not exist.</exception>
    public static string ReadInput(int day)
    {
        var relativePath = Path.Combine("Inputs", $"day{day:D2}.txt");

        // Next to the project when started from its folder, next to the executable otherwise
        var path = File.Exists(relativePath) ? relativePath : Path.Combine(AppContext.BaseDirectory, relativePath);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Input file not found: {relativePath}\n" +
                $"Save your puzzle input as Inputs/day{day:D2}.txt in the 2026 project folder.\n" +
                $"Get your input from: https://adventofcode.com/2026/day/{day}/input");
        }

        return File.ReadAllText(path);
    }
}
