<div align="center">

# 🎄 Advent of Code

My solutions to [Advent of Code](https://adventofcode.com), one folder and one project per year.

![.NET](https://img.shields.io/badge/.NET-8%20%7C%2010%20%7C%2011-512BD4?logo=dotnet&logoColor=white)
![Python](https://img.shields.io/badge/Python-3-3776AB?logo=python&logoColor=white)

</div>

## Years

| Year | Language | Solutions | Puzzles | Community |
| :--: | :------- | :-------- | :------ | :-------- |
| 2015 | Python 3 | [`2015/`](2015) | [adventofcode.com/2015](https://adventofcode.com/2015) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2015/) |
| 2023 | C# on .NET 8 | [`2023/`](2023) | [adventofcode.com/2023](https://adventofcode.com/2023) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2023/) |
| 2025 | C# on .NET 10 | [`2025/`](2025) | [adventofcode.com/2025](https://adventofcode.com/2025) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2025/) |
| 2026 | C# on .NET 11 | [`2026/`](2026) | [adventofcode.com/2026](https://adventofcode.com/2026) | [Megathreads](https://www.reddit.com/r/adventofcode/wiki/archives/solution_megathreads/2026/) |

## Progress

![Stars per day for each year](progress/progress.svg)

## Running the solutions

### 2026

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).

```bash
cd 2026
dotnet run
```

An interactive menu built with [Spectre.Console](https://spectreconsole.net/) lists the solved days and prints both answers with their run time.

### 2025

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
cd 2025
dotnet run
```

Same interactive menu as 2026.

### 2023

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd 2023
dotnet run
```

Enter a day number to run it, `0` to quit.

### 2015

Requires Python 3. Each day is its own script:

```bash
python 2015/Solutions/Day01.py
```

## Puzzle inputs

Puzzle inputs are not committed, as [Advent of Code asks](https://adventofcode.com/about). Download yours from each puzzle page and save it where the year expects it:

| Year | Input file | Example |
| :--: | :--------- | :------ |
| 2015 | `2015/Inputs/dayNN.txt` | `2015/Inputs/day01.txt` |
| 2023 | `2023/Inputs/NN.txt` | `2023/Inputs/01.txt` |
| 2025 | `2025/Inputs/dayNN.txt` | `2025/Inputs/day01.txt` |
| 2026 | `2026/Inputs/dayNN.txt` | `2026/Inputs/day01.txt` |

## Repository layout

```text
advent-of-code/
├── 2015/              Python, one script per day
│   ├── Solutions/     Day01.py ... Day08.py
│   └── Inputs/        puzzle inputs, not committed
├── 2023/              AoC23 console app, .NET 8
│   ├── Solutions/     Day_01.cs ... Day_14.cs
│   └── Inputs/        puzzle inputs, not committed
├── 2025/              AoC25 console app, .NET 10
│   ├── Core/          ISolution, SolutionRunner, InputHelper
│   ├── Solutions/     Day01.cs ... Day05.cs
│   └── Inputs/        puzzle inputs, not committed
├── 2026/              AoC26 console app, .NET 11
│   ├── Core/          ISolution, SolutionRunner, InputReader, InputParsing
│   ├── Solutions/     Day01.cs ...
│   └── Inputs/        puzzle inputs, not committed
├── progress/          progress card: progress.txt, render.py, progress.svg
└── README.md
```

## Credits

[Advent of Code](https://adventofcode.com/about) is created by Eric Wastl.
