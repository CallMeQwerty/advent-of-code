using AoC26.Core;

namespace AoC26.Solutions;

public class Day06 : ISolution
{
    public string Title => "Day 6: Obscured Airfield";

    // Implementation for Part 1
    public long SolvePart1(string input)
    {
        var connections = ParseConnections(input);

        // For every ID, the number of steps to the ID farthest away from it
        var farthest = connections.Keys.ToDictionary(id => id, id => Distances(connections, id).Values.Max());

        // The middle is the ID whose farthest ID is the closest
        return farthest.MinBy(pair => pair.Value).Key;
    }

    // Implementation for Part 2
    public long SolvePart2(string input)
    {
        var connections = ParseConnections(input);
        var positions = GridPositions(connections);

        // The real positions given in the puzzle
        var position = RealPosition(positions, 2026,
        [
            new KnownPosition(1, new Point(47, 30)),
            new KnownPosition(2, new Point(29, 59)),
            new KnownPosition(3, new Point(56, 35)),
        ]);

        // Both numbers written one after the other, e.g. (12, 34) = 1234
        return long.Parse($"{position.X}{position.Y}");
    }

    // Each line is "ID-connection,connection,...", e.g. 256-237,1138,1310. Fill ID's connections both ways
    private static Dictionary<int, List<int>> ParseConnections(string input)
    {
        Dictionary<int, List<int>> connections = [];

        foreach (var line in input.Lines())
        {
            var parts = line.Split('-');
            var id = int.Parse(parts[0]);
            if (!connections.ContainsKey(id)) connections.Add(id, []);

            foreach (var other in parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse))
            {
                if (!connections.ContainsKey(other)) connections.Add(other, []);

                connections[id].Add(other);
                connections[other].Add(id);
            }
        }

        return connections;
    }

    // Steps from start to every ID
    private static Dictionary<int, int> Distances(Dictionary<int, List<int>> connections, int start)
    {
        // Steps from start to every ID reached so far
        Dictionary<int, int> distances = new() { [start] = 0 };
        var queue = new Queue<int>([start]);

        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            var distance = distances[id];

            foreach (var next in connections[id])
            {
                if (!distances.ContainsKey(next))
                {
                    distances.Add(next, distance + 1);
                    queue.Enqueue(next);
                }
            }
        }

        return distances;
    }

    // Every ID's position in the grid, worked out from the connections only.
    private static Dictionary<int, Point> GridPositions(Dictionary<int, List<int>> connections)
    {
        // Corners are the only IDs with 2 connections
        var corners = connections.Keys.Where(id => connections[id].Count == 2).ToList();
        var fromCorner = Distances(connections, corners[0]);

        // The opposite corner is two sides away, so one side is half of the longest distance
        var side = fromCorner.Values.Max() / 2;
        var otherCorner = corners.First(id => fromCorner[id] == side);
        var fromOtherCorner = Distances(connections, otherCorner);

        // From (0, 0) the distance is x + y, from (side, 0) it is (side - x) + y
        return connections.Keys.ToDictionary(
            id => id,
            id => new Point(
                (fromCorner[id] - fromOtherCorner[id] + side) / 2,
                (fromCorner[id] + fromOtherCorner[id] - side) / 2));
    }

    // The real position of target, from three IDs whose real positions are known.
    private static Point RealPosition(Dictionary<int, Point> grid, int target, KnownPosition[] known)
    {
        var (first, second, third) = (known[0], known[1], known[2]);

        var u = grid[second.Id] - grid[first.Id];
        var v = grid[third.Id] - grid[first.Id];
        var w = grid[target] - grid[first.Id];

        var det = Cross(u, v);
        var a = Cross(w, v);
        var b = Cross(u, w);

        var realU = second.Real - first.Real;
        var realV = third.Real - first.Real;

        // Dividing by det last keeps everything in whole numbers
        return first.Real + new Point(
            (a * realU.X + b * realV.X) / det,
            (a * realU.Y + b * realV.Y) / det);
    }

    // The 2D cross product: zero when the two steps point the same way
    private static int Cross(Point p, Point q) => p.X * q.Y - p.Y * q.X;

    // An ID whose real position is given in the puzzle
    private record KnownPosition(int Id, Point Real);
}
