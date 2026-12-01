# Advent of Code

My [Advent of Code](https://adventofcode.com/) solutions in C#, using [AoCHelper](https://github.com/eduherminio/AoCHelper) to run them and time them.

## Getting started

Requires [mise](https://mise.jdx.dev/), which installs the .NET SDK for you.

```sh
mise install
mise run build
```

To have inputs downloaded for you, add your adventofcode.com `session` cookie to `mise.local.toml` (gitignored):

```toml
[env]
AOC_SESSION = "your-session-cookie"
```

## Usage

```sh
mise run new 3        # create Day_03.cs and fetch Inputs/03.txt
mise run solve        # solve the latest day
mise run solve 3 5    # solve specific days
mise run solve all    # solve every day
```

## Structure

```
src/AdventOfCode2026/
  Day_01.cs        one class per day
  Inputs/01.txt    puzzle input (not committed)
```

To start a new year, copy the previous year's project to `src/AdventOfCode<year>`, add it with `dotnet sln add`, and change `AOC_YEAR` in `mise.toml`.

Inputs are not committed, because Advent of Code asks people [not to share them](https://adventofcode.com/about#faq_copying).
