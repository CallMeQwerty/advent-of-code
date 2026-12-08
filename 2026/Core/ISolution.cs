namespace AoC26.Core;

/// <summary>
/// Interface for Advent of Code solution implementations.
/// </summary>
public interface ISolution
{
    /// <summary>
    /// Title of the Advent of Code challenge.
    /// </summary>
    string Title { get; }

    /// <summary>
    /// Solves Part 1 of the puzzle using the input data.
    /// </summary>
    /// <param name="input">The input string containing the puzzle data to be processed. Cannot be null.</param>
    /// <returns>The answer to Part 1 as it is typed into Advent of Code, e.g. a number or a coordinate like "12,34".</returns>
    string SolvePart1(string input);

    /// <summary>
    /// Solves Part 2 of the puzzle using the input data.
    /// </summary>
    /// <param name="input">The input string containing the puzzle data to be processed. Cannot be null.</param>
    /// <returns>The answer to Part 2 as it is typed into Advent of Code, e.g. a number or a coordinate like "12,34".</returns>
    string SolvePart2(string input);
}
