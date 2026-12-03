namespace AdventOfCode2026;

public sealed class Day_02 : BaseDay
{
    private readonly WaypointPattern _pattern;
    private readonly Program _program;

    public Day_02()
    {
        _pattern = new WaypointPattern([
            Waypoint.Red,
            Waypoint.Orange,
            Waypoint.Yellow,
            Waypoint.Green,
            Waypoint.Blue,
            Waypoint.Violet
        ]);

        var lines = File.ReadAllLines(InputFilePath);

        _program = Program.FromString(lines[0]);
    }

    public override ValueTask<string> Solve_1() => new(GetDistanceTraveled(_program).ToString());

    private int GetDistanceTraveled(Program program)
    {
        var currentWaypoint = _pattern.Waypoints.First();
        var distanceTraveled = 0;

        foreach (var waypoint in program.Waypoints)
        {
            distanceTraveled += _pattern.DistanceBetween(currentWaypoint, waypoint);
            currentWaypoint = waypoint;
        }

        return distanceTraveled;
    }

    public override ValueTask<string> Solve_2() => new(Solve_Q2().ToString());

    private int Solve_Q2()
    {
        var mostOptimalPattern = new WaypointPattern([
            Waypoint.Red,
            Waypoint.Violet,
            Waypoint.Blue,
            Waypoint.Green,
            Waypoint.Yellow,
            Waypoint.Orange
        ]);

        var originalProgram = _program;
        var mostOptimalProgram = new Program([]);
        while (originalProgram.StillHasWaypoints())
        {
            var mostOptimalWaypoint = mostOptimalPattern.Waypoints.First(wp => originalProgram.Waypoints.Contains(wp));
            mostOptimalProgram = mostOptimalProgram.Append(mostOptimalWaypoint);
            originalProgram = originalProgram.RemoveFirstOccurrence(mostOptimalWaypoint);
        }

        return GetDistanceTraveled(mostOptimalProgram);
    }
}

public record Waypoint(char Encoding)
{
    public static Waypoint Red { get; } = new('r');
    public static Waypoint Orange { get; } = new('o');
    public static Waypoint Yellow { get; } = new('y');
    public static Waypoint Green { get; } = new('g');
    public static Waypoint Blue { get; } = new('b');
    public static Waypoint Violet { get; } = new('v');
}

public record WaypointPattern(Waypoint[] Waypoints)
{
    public int DistanceBetween(Waypoint from, Waypoint to)
    {
        var fromIndex = Array.IndexOf(Waypoints, from);
        var toIndex = Array.IndexOf(Waypoints, to);

        if (fromIndex == -1 || toIndex == -1)
        {
            throw new InvalidOperationException("Waypoints must be part of the pattern.");
        }

        int distance;

        if (toIndex > fromIndex)
        {
            distance = toIndex - fromIndex;
        }
        else
        {
            distance = Waypoints.Length - fromIndex + toIndex;
        }

        return distance;
    }
}

public record Program(Waypoint[] Waypoints)
{
    public static Program FromString(string input)
    {
        var waypoints = input.Select(c => c switch
        {
            'r' => Waypoint.Red,
            'o' => Waypoint.Orange,
            'y' => Waypoint.Yellow,
            'g' => Waypoint.Green,
            'b' => Waypoint.Blue,
            'v' => Waypoint.Violet,
            _ => throw new InvalidOperationException($"Invalid waypoint encoding: {c}")
        }).ToArray();

        return new Program(waypoints);
    }

    public bool StillHasWaypoints() => Waypoints.Length > 0;

    public Program RemoveFirstOccurrence(Waypoint waypoint)
    {
        var index = Array.IndexOf(Waypoints, waypoint);
        if (index == -1)
        {
            throw new InvalidOperationException("Waypoint not found in the program.");
        }

        var newWaypoints = Waypoints.Where((_, i) => i != index).ToArray();

        return new Program(newWaypoints);
    }

    public Program Append(Waypoint waypoint)
    {
        var newWaypoints = Waypoints.Append(waypoint).ToArray();
        return new Program(newWaypoints);
    }

    public override string ToString() => new(Waypoints.Select(wp => wp.Encoding).ToArray());
}
