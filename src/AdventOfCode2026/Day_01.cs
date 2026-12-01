namespace AdventOfCode2026;

public sealed class Day_01 : BaseDay
{
    private readonly int[] _ids;

    public Day_01()
    {
        var lines = File.ReadAllLines(InputFilePath);
        _ids = lines.Select(int.Parse).ToArray();
    }

    public override ValueTask<string> Solve_1() => new(Solve_Q1().ToString());

    private int Solve_Q1()
    {
        return _ids
            .GroupBy(id => id)
            .OrderByDescending(grouping => grouping.Count())
            .Take(3)
            .Select(grouping => grouping.Key)
            .Aggregate((left, right) => left * right);
    }

    public override ValueTask<string> Solve_2() => new(Solve_Q2().ToString());

    private int Solve_Q2()
    {
        return _ids
            .GroupBy(id => id)
            .OrderBy(grouping => grouping.Count())
            .Take(3)
            .Select(grouping => grouping.Key)
            .Aggregate((left, right) => left * right);
    }
}
