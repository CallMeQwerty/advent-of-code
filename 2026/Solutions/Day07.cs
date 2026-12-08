using AoC26.Core;

namespace AoC26.Solutions;

public class Day07 : ISolution
{
    public string Title => "Day 7: Lava Flows";

    // Implementation for Part 1
    public string SolvePart1(string input) => PositionOf(input, "SHOVEL");

    // Implementation for Part 2
    public string SolvePart2(string input) => PositionOf(input, "X");

    // Solves all instructions and gives the position of one name, as "x,y"
    private static string PositionOf(string input, string name)
    {
        var instructions = input.Lines().Select(ParseInstruction).ToList();
        var position = SolvePositions(instructions)[name];

        return $"{position.X},{position.Y}";
    }

    private static Instruction ParseInstruction(string line)
    {
        return line.Split(' ') switch
        {
            [var name, "is", "at", var position] => new At(name, ParsePoint(position)),
            [var name, "is", var offset, "from", var other] => new Offset(name, ParsePoint(offset), other),
            [var name, "is", "between", var first, "and", var second] => new Between(name, first, second),
            _ => throw new FormatException($"Unknown instruction: {line}"),
        };
    }

    private static Point ParsePoint(string text)
    {
        var parts = text.Split(',');

        return new Point(int.Parse(parts[0]), int.Parse(parts[1]));
    }

    private static Dictionary<string, Point> SolvePositions(List<Instruction> instructions)
    {
        var remaining = instructions.Select(ToEquation).ToList();
        var names = remaining.SelectMany(equation => equation.Names).Distinct().ToList();

        Dictionary<string, Equation> definitions = [];

        foreach (var name in names)
        {
            var pivot = remaining.FirstOrDefault(equation => equation.Has(name));

            // No equation is left for this name: nothing pins it down
            if (pivot is null) continue;

            remaining.Remove(pivot);

            foreach (var other in remaining.Concat(definitions.Values))
            {
                if (other.Has(name)) other.Eliminate(name, pivot);
            }

            definitions.Add(name, pivot);
        }

        Dictionary<string, Point> positions = [];

        foreach (var (name, equation) in definitions)
        {
            // Still mentions a free name, so it has no single position
            if (equation.Names.Count != 1) continue;

            // The equation now reads "number · name = right-hand side"
            var number = equation.Of(name);

            // Only whole positions can be points
            if (equation.RightX % number != 0 || equation.RightY % number != 0) continue;

            positions.Add(name, new Point((int)(equation.RightX / number), (int)(equation.RightY / number)));
        }

        return positions;
    }

    private abstract record Instruction(string Name);
    private record At(string Name, Point Position) : Instruction(Name);
    private record Offset(string Name, Point Step, string From) : Instruction(Name);
    private record Between(string Name, string First, string Second) : Instruction(Name);

    private static Equation ToEquation(Instruction instruction)
    {
        var equation = new Equation();

        switch (instruction)
        {
            case At at:
                equation.Add(at.Name, 1);
                equation.RightX = at.Position.X;
                equation.RightY = at.Position.Y;
                break;

            case Offset offset:
                equation.Add(offset.Name, 1);
                equation.Add(offset.From, -1);
                equation.RightX = offset.Step.X;
                equation.RightY = offset.Step.Y;
                break;

            case Between between:
                equation.Add(between.Name, 2);
                equation.Add(between.First, -1);
                equation.Add(between.Second, -1);
                break;
        }

        return equation;
    }

    private class Equation
    {
        // The left-hand side: the number in front of each name
        private readonly Dictionary<string, long> _left = [];

        public long RightX { get; set; }
        public long RightY { get; set; }

        public IReadOnlyCollection<string> Names => _left.Keys;
        public bool Has(string name) => _left.ContainsKey(name);
        public long Of(string name) => _left.GetValueOrDefault(name);

        public void Add(string name, long number)
        {
            Set(name, Of(name) + number);
        }

        public void Eliminate(string name, Equation other)
        {
            var mine = Of(name);
            var theirs = other.Of(name);

            foreach (var key in _left.Keys.ToList())
            {
                _left[key] *= theirs;
            }

            RightX *= theirs;
            RightY *= theirs;

            foreach (var (key, number) in other._left)
            {
                Set(key, Of(key) - mine * number);
            }

            RightX -= mine * other.RightX;
            RightY -= mine * other.RightY;

            var divisor = Gcd(RightX, RightY);

            foreach (var number in _left.Values)
            {
                divisor = Gcd(divisor, number);
            }

            if (divisor <= 1) return;

            foreach (var key in _left.Keys.ToList())
            {
                _left[key] /= divisor;
            }

            RightX /= divisor;
            RightY /= divisor;
        }

        private void Set(string name, long number)
        {
            if (number == 0) _left.Remove(name);
            else _left[name] = number;
        }

        private static long Gcd(long a, long b) => b == 0 ? Math.Abs(a) : Gcd(b, a % b);
    }
}
