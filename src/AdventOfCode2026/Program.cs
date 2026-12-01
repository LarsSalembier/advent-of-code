// Usage:
//   dotnet run            -> solve the latest day
//   dotnet run -- all     -> solve every day
//   dotnet run -- 3 5     -> solve days 3 and 5

Action<SolverConfiguration> options = o =>
{
    o.ShowConstructorElapsedTime = true;
    o.ShowTotalElapsedTimePerDay = true;
};

await (args switch
{
    [] => Solver.SolveLast(options),
    ["all"] => Solver.SolveAll(options),
    _ => Solver.Solve(args.Select(uint.Parse).ToList(), options),
});
