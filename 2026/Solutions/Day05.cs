using AoC26.Core;

namespace AoC26.Solutions;

public class Day05 : ISolution
{
    public string Title => "Day 5: Rhythmic Factory";

    // Hardcoded input to the functions
    private static readonly List<Func<long, long>> Operations =
    [
        n => Append(n, 9),              // [9]
        n => Multiply(n, 9),            // [*9]
        n => Divide(n, 2),              // [/2]
        n => ReplaceDigit(n, '1', '9'), // [1->9]
        n => ToOctal(n),                // [oct]
        n => Backspace(n),              // [bksp]
    ];

    // Implementation for Part 1
    public string SolvePart1(string input)
    {
        // Every sequence of three operations from 0, repeats allowed.
        HashSet<long> outcomes = [];

        foreach (var first in Operations)
        {
            foreach (var second in Operations)
            {
                foreach (var third in Operations)
                {
                    outcomes.Add(third(second(first(0))));
                }
            }
        }

        return outcomes.Sum().ToString();
    }

    // Implementation for Part 2
    public string SolvePart2(string input)
    {
        // Every number that resulted by any operation till the limit of 4 digits, starting from 0.
        HashSet<long> seen = [0];
        var queue = new Queue<long>([0]);

        while (queue.Count > 0)
        {
            var number = queue.Dequeue();

            foreach (var operation in Operations)
            {
                var next = operation(number);

                // More than 4 digits ends the sequence, and that number is dropped
                if (next > 9999) continue;

                if (seen.Add(next)) queue.Enqueue(next);
            }
        }

        return seen.Sum().ToString();
    }

    private static long Append(long number, long digit) => number * 10 + digit;
    private static long Multiply(long number, long factor) => number * factor;
    private static long Divide(long number, long divisor) => number / divisor;
    private static long ReplaceDigit(long number, char from, char to) => long.Parse(number.ToString().Replace(from, to));
    private static long ToOctal(long number) => long.Parse(Convert.ToString(number, 8));
    private static long Backspace(long number) => number / 10;
}
