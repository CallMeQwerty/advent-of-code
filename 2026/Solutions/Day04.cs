using AoC26.Core;

namespace AoC26.Solutions;

public class Day04 : ISolution
{
    public string Title => "Day 4: Perilous Pier";

    // Implementation for Part 1
    public string SolvePart1(string input)
    {
        var lines = input.CharLines();
        long total = 0;

        foreach (var line in lines)
        {
            total += ShortestPattern(line);
        }

        return total.ToString();
    }

    // Implementation for Part 2
    public string SolvePart2(string input)
    {
        var line = input.JoinedChars();

        return ShortestPattern(line).ToString();
    }

    // The shortest pattern length that fills the line on repeat. A pattern as long as the line always fits.
    private static int ShortestPattern(List<char> line)
    {
        for (var k = 1; k <= line.Count; k++)
        {
            if (Fits(line, k)) return k;
        }

        return line.Count;
    }

    // Writes the line in rows of k: it fits if no column holds two different colours, '?' matching anything
    private static bool Fits(List<char> line, int k)
    {
        // The colour known so far in each column, '?' while there is none yet
        var columns = new char[k];
        Array.Fill(columns, '?');

        for (var i = 0; i < line.Count; i++)
        {
            if (line[i] == '?') continue;

            var column = i % k;

            if (columns[column] == '?')
            {
                columns[column] = line[i];
            }
            else if (columns[column] != line[i])
            {
                return false;
            }
        }

        return true;
    }
}
