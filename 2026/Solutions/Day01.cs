using AoC26.Core;

namespace AoC26.Solutions;

public class Day01 : ISolution
{
    public string Title => "Day 1: Dusty Shed";

    // Implementation for Part 1
    public string SolvePart1(string input)
    {
        var numbers = input.Lines<int>();

        int[] mostFrequent = [.. numbers
            .GroupBy(n => n)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .Select(group => group.Key)];

        return ((long)mostFrequent[0] * mostFrequent[1] * mostFrequent[2]).ToString();
    }

    // Implementation for Part 2
    public string SolvePart2(string input)
    {
        var numbers = input.Lines<int>();

        int[] leastFrequent = [.. numbers
            .GroupBy(n => n)
            .OrderBy(group => group.Count())
            .Take(3)
            .Select(group => group.Key)];

        return ((long)leastFrequent[0] * leastFrequent[1] * leastFrequent[2]).ToString();
    }
}
