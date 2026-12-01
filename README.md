<div align="center">

# 🎄 Advent of Code

My solutions to [Advent of Code](https://adventofcode.com), one folder and one project per year.<br>
Still learning!

![.NET](https://img.shields.io/badge/.NET-8%20%7C%2010-512BD4?logo=dotnet&logoColor=white)
![Python](https://img.shields.io/badge/Python-3-3776AB?logo=python&logoColor=white)

</div>

## Years

| Year | Language | Stars | Solutions | Puzzles | Community |
| :--: | :------- | :---: | :-------- | :------ | :-------- |
| 2015 | Python 3 | 16 / 50 ⭐ | [`2015/`](2015) | [adventofcode.com/2015](https://adventofcode.com/2015) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2015/) |
| 2023 | C# on .NET 8 | 25 / 50 ⭐ | [`2023/`](2023) | [adventofcode.com/2023](https://adventofcode.com/2023) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2023/) |
| 2025 | C# on .NET 10 | 10 / 24 ⭐ | [`2025/`](2025) | [adventofcode.com/2025](https://adventofcode.com/2025) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2025/) |

## Progress

✅ both parts &nbsp;·&nbsp; 🟡 part 1 only &nbsp;·&nbsp; 🔴 not solved yet. A solved day links to its solution.

| Day | 2015 | 2023 | 2025 |
| :-: | :--: | :--: | :--: |
| 1 | [✅](2015/01.py) | [✅](2023/Solutions/Day_01.cs) | [✅](2025/Solutions/Day01.cs) |
| 2 | [✅](2015/02.py) | [✅](2023/Solutions/Day_02.cs) | [✅](2025/Solutions/Day02.cs) |
| 3 | [✅](2015/03.py) | [✅](2023/Solutions/Day_03.cs) | [✅](2025/Solutions/Day03.cs) |
| 4 | [✅](2015/04.py) | [✅](2023/Solutions/Day_04.cs) | [✅](2025/Solutions/Day04.cs) |
| 5 | [✅](2015/05.py) | [✅](2023/Solutions/Day_05.cs) | [✅](2025/Solutions/Day05.cs) |
| 6 | [✅](2015/06.py) | [✅](2023/Solutions/Day_06.cs) | 🔴 |
| 7 | [✅](2015/07.py) | [✅](2023/Solutions/Day_07.cs) | 🔴 |
| 8 | [✅](2015/08.py) | [✅](2023/Solutions/Day_08.cs) | 🔴 |
| 9 | 🔴 | [✅](2023/Solutions/Day_09.cs) | 🔴 |
| 10 | 🔴 | [🟡](2023/Solutions/Day_10.cs) | 🔴 |
| 11 | 🔴 | [✅](2023/Solutions/Day_11.cs) | 🔴 |
| 12 | 🔴 | [🟡](2023/Solutions/Day_12.cs) | 🔴 |
| 13 | 🔴 | [✅](2023/Solutions/Day_13.cs) | |
| 14 | 🔴 | [🟡](2023/Solutions/Day_14.cs) | |
| 15 | 🔴 | 🔴 | |
| 16 | 🔴 | 🔴 | |
| 17 | 🔴 | 🔴 | |
| 18 | 🔴 | 🔴 | |
| 19 | 🔴 | 🔴 | |
| 20 | 🔴 | 🔴 | |
| 21 | 🔴 | 🔴 | |
| 22 | 🔴 | 🔴 | |
| 23 | 🔴 | 🔴 | |
| 24 | 🔴 | 🔴 | |
| 25 | 🔴 | 🔴 | |

Advent of Code 2025 has 12 days, so its column stops there.

## Running the solutions

### 2025

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
cd 2025
dotnet run
```

An interactive menu built with [Spectre.Console](https://spectreconsole.net/) lists the solved days and prints both answers with their run time.

### 2023

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd 2023
dotnet run
```

Enter a day number to run it, `0` to quit.

### 2015

Requires Python 3. Run the scripts from the repository root, they read `2015/inputs/NN.txt` relative to it:

```bash
python 2015/01.py
```

## Puzzle inputs

Puzzle inputs are not committed, as [Advent of Code asks](https://adventofcode.com/about). Download yours from each puzzle page and save it where the year expects it:

| Year | Input file | Example |
| :--: | :--------- | :------ |
| 2015 | `2015/inputs/NN.txt` | `2015/inputs/01.txt` |
| 2023 | `2023/Inputs/NN.txt` | `2023/Inputs/01.txt` |
| 2025 | `2025/Inputs/dayNN.txt` | `2025/Inputs/day01.txt` |

## Adding a new day

For the current year, 2025:

1. Create `2025/Solutions/DayNN.cs`:

   ```csharp
   using AoC25.Core;

   namespace AoC25.Solutions;

   public class Day06 : ISolution
   {
       public string Title => "Day 6: Puzzle title";

       public long SolvePart1(string input) => 0;

       public long SolvePart2(string input) => 0;
   }
   ```

2. Save the puzzle input as `2025/Inputs/day06.txt`.
3. Run it. The class is discovered automatically, there is nothing to register. Keep the `Day N: ...` title format, the menu reads the day number from it.
4. Update the progress table and the star count above.

A new year gets its own folder and project, for example `2026/AoC26.csproj`, plus a row and a column in the tables above.

## Repository layout

```text
advent-of-code/
├── 2015/              Python, one script per day
│   └── inputs/        puzzle inputs, not committed
├── 2023/              AoC23 console app, .NET 8
│   ├── Solutions/     Day_01.cs ... Day_14.cs
│   └── Inputs/        puzzle inputs, not committed
├── 2025/              AoC25 console app, .NET 10
│   ├── Core/          ISolution, SolutionRunner, InputHelper
│   ├── Solutions/     Day01.cs ... Day05.cs
│   └── Inputs/        puzzle inputs, not committed
└── README.md
```

## Credits

[Advent of Code](https://adventofcode.com/about) is created by Eric Wastl.
