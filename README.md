<div align="center">

# 🎄 Advent of Code

My solutions to [Advent of Code](https://adventofcode.com), one folder and one project per year.

![.NET](https://img.shields.io/badge/.NET-8%20%7C%2010-512BD4?logo=dotnet&logoColor=white)
![Python](https://img.shields.io/badge/Python-3-3776AB?logo=python&logoColor=white)

</div>

## Years

| Year | Language | Stars | Solutions | Puzzles | Community |
| :--: | :------- | :---: | :-------- | :------ | :-------- |
| 2015 | Python 3 | 16 / 50 | [`2015/`](2015) | [adventofcode.com/2015](https://adventofcode.com/2015) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2015/) |
| 2023 | C# on .NET 8 | 25 / 50 | [`2023/`](2023) | [adventofcode.com/2023](https://adventofcode.com/2023) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2023/) |
| 2025 | C# on .NET 10 | 10 / 24 | [`2025/`](2025) | [adventofcode.com/2025](https://adventofcode.com/2025) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2025/) |

## Progress

```text
Day    1  2  3  4  5  6  7  8  9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25
2015  ** ** ** ** ** ** ** ** ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ··
2023  ** ** ** ** ** ** ** ** ** *· ** *· ** *· ·· ·· ·· ·· ·· ·· ·· ·· ·· ·· ··
2025  ** ** ** ** ** ·· ·· ·· ·· ·· ·· ··
```

`**` both parts, `*·` part 1 only, `··` not solved yet. Advent of Code 2025 has 12 days.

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
