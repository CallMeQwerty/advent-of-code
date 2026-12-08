using AoC26.Core;

namespace AoC26.Solutions;

public class Day02 : ISolution
{
    public string Title => "Day 2: Fulminating Farmland";

    private static readonly List<char> Pattern = ['r', 'o', 'y', 'g', 'b', 'v'];

    // Implementation for Part 1
    public string SolvePart1(string input)
    {
        var chars = input.Chars();

        return Distance(chars).ToString();
    }

    // Implementation for Part 2
    public string SolvePart2(string input)
    {
        var counts = input.Chars().CountBy(c => c).ToDictionary();

        List<char> longest = [];

        // From the starting position r, then backwards: r, v, b, g, y, o
        for (var step = 0; step < Pattern.Count; step++)
        {
            var c = Pattern[(Pattern.Count - step) % Pattern.Count];

            for (var n = 0; n < counts.GetValueOrDefault(c); n++)
            {
                longest.Add(c);
            }
        }

        return Distance(longest).ToString();
    }

    // Walks the pattern from its start, always moving at least once, until each char is matched
    private static ulong Distance(IEnumerable<char> chars)
    {
        ulong distance = 0;
        var index = 0;

        foreach (var c in chars)
        {
            do
            {
                index = (index + 1) % Pattern.Count;
                distance++;
            } while (Pattern[index] != c);
        }

        return distance;
    }
}
