using AoC26.Core;

namespace AoC26.Solutions;

public class Day03 : ISolution
{
    public string Title => "Day 3: Foggy Forest";

    // Implementation for Part 1
    public string SolvePart1(string input)
    {
        var grid = input.Grid();
        var trees = grid.FindAll('#');
        long total = 0;

        for (var i = 0; i < trees.Count; i++)
        {
            for (var j = i + 1; j < trees.Count; j++)
            {
                var edge = trees[j] - trees[i];
                if (edge.Y != 0) break;

                var down = new Point(0, edge.X);

                if (grid.Is(trees[i] + down, '#') && grid.Is(trees[j] + down, '#'))
                {
                    total++;
                }
            }
        }

        return total.ToString();
    }

    // Implementation for Part 2
    public string SolvePart2(string input)
    {
        var grid = input.Grid();
        var trees = grid.FindAll('#');
        long total = 0;

        for (var i = 0; i < trees.Count; i++)
        {
            for (var j = i + 1; j < trees.Count; j++)
            {
                var edge = trees[j] - trees[i];
                if (edge.X <= 0) continue;

                var down = Direction.TurnRight(edge);

                if (grid.Is(trees[i] + down, '#') && grid.Is(trees[j] + down, '#'))
                {
                    total++;
                }
            }
        }

        return total.ToString();
    }
}
