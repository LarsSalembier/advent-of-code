namespace AdventOfCode2026;

public sealed class Day_03 : BaseDay
{
    private readonly Map _map;

    public Day_03()
    {
        var lines = File.ReadAllLines(InputFilePath);
        _map = Map.FromLines(lines);
    }

    public override ValueTask<string> Solve_1()
        => new(Solve_Q1().ToString());

    public override ValueTask<string> Solve_2()
        => new(Solve_Q2().ToString());

    private int Solve_Q1()
        => _map.GetAmountOfSquares(rotated: false);

    private int Solve_Q2()
        => _map.GetAmountOfSquares(rotated: true);
}

public readonly record struct Coordinate(int X, int Y)
{
    public static Coordinate operator +(Coordinate a, Coordinate b)
        => new(a.X + b.X, a.Y + b.Y);

    public static Coordinate operator -(Coordinate a, Coordinate b)
        => new(a.X - b.X, a.Y - b.Y);

    public Coordinate Rotate90Clockwise()
        => new(-Y, X);
}

public record Map(HashSet<Coordinate> Trees)
{
    public static Map FromLines(string[] lines)
    {
        var width = lines[0].Length;
        var height = lines.Length;

        var trees = new HashSet<Coordinate>();

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (lines[y][x] == '#')
                {
                    trees.Add(new Coordinate(x, y));
                }
                else if (lines[y][x] != '.')
                {
                    throw new ArgumentException(
                        $"Invalid character '{lines[y][x]}' for position content.");
                }
            }
        }

        return new Map(trees);
    }

    public int GetAmountOfSquares(bool rotated)
    {
        var totalAmountOfSquares = 0;

        foreach (var tree in Trees)
        {
            foreach (var adjacentTree in Trees)
            {
                var direction = adjacentTree - tree;

                if (direction.X <= 0 || direction.Y > 0)
                    continue;

                if (!rotated && direction.Y != 0)
                    continue;

                var perpendicular = direction.Rotate90Clockwise();

                var otherAdjacentTree = tree + perpendicular;
                var oppositeTree = adjacentTree + perpendicular;

                if (HasTreeAt(otherAdjacentTree)
                    && HasTreeAt(oppositeTree))
                {
                    totalAmountOfSquares++;
                }
            }
        }

        return totalAmountOfSquares;
    }

    public bool HasTreeAt(Coordinate coordinate)
        => Trees.Contains(coordinate);
}
