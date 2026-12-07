using AdventOfCode.Core;
using Microsoft.Z3;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

internal class Day07 : BaseDay<string>
{
    public override async Task<string> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n");

        var locations = new Dictionary<string, (long, long)>();
        var queueRelative = new Queue<(string, string, (long, long))>();
        var queueBetween = new Queue<(string, string, string)>();

        ProcessInput(inputs, locations, queueRelative, queueBetween);

        while (!locations.ContainsKey("SHOVEL") && (queueRelative.Count > 0 || queueBetween.Count > 0))
        {
            if (queueRelative.Count > 0)
            {
                var (name, referenceName, (dx, dy)) = queueRelative.Dequeue();
                ProcessRelative(name, dx, dy, referenceName, locations, queueRelative);
            }
            if (queueBetween.Count > 0)
            {
                var (name, loc1Name, loc2Name) = queueBetween.Dequeue();
                ProcessBetween(name, loc1Name, loc2Name, locations, queueBetween);
            }
        }

        string answer = locations["SHOVEL"].ToString();

        return answer;
    }

    public override async Task<string> Puzzle2(string data)
    {
        var inputs = data.Split("\r\n");

        using var context = new Context();
        var solver = context.MkSolver();
        var variables = new List<RealExpr>();

        ProcessInputWithSolver(inputs, context, solver, variables);

        var status = solver.Check();

        string answer = "";
        if (status != Status.SATISFIABLE)
        {
            answer = "No solution found.";
        }
        else
        {
            var model = solver.Model;

            var X_x = model.Evaluate(variables.First(x => x.ToString() == "X_x"), true);
            var X_y = model.Evaluate(variables.First(x => x.ToString() == "X_y"), true);
            answer = $"({X_x},{X_y})";
        }
        return answer;
    }

    private static void ProcessInput(
        IEnumerable<string> inputs,
        Dictionary<string, (long, long)> locations,
        Queue<(string, string, (long, long))> queueRelative,
        Queue<(string, string, string)> queueBetween)
    {
        var patternAbsolute = @"(.+) is at (\d+),(\d+)";
        var patternRelative = @"(.+) is ([\+\-]\d+),([\+\-]\d+) from (.+)";
        var patternBetween = @"(.+) is between (.+) and (.+)";

        foreach (var input in inputs)
        {
            if (Regex.IsMatch(input, patternAbsolute))
            {
                var match = Regex.Match(input, patternAbsolute);
                var name = match.Groups[1].Value;
                var x = long.Parse(match.Groups[2].Value);
                var y = long.Parse(match.Groups[3].Value);

                ProcessAbsolute(name, x, y, locations);
            }
            else if (Regex.IsMatch(input, patternRelative))
            {
                var match = Regex.Match(input, patternRelative);
                var name = match.Groups[1].Value;
                var dx = long.Parse(match.Groups[2].Value);
                var dy = long.Parse(match.Groups[3].Value);
                var referenceName = match.Groups[4].Value;

                ProcessRelative(name, dx, dy, referenceName, locations, queueRelative);
            }
            else if (Regex.IsMatch(input, patternBetween))
            {
                var match = Regex.Match(input, patternBetween);
                var name = match.Groups[1].Value;
                var loc1Name = match.Groups[2].Value;
                var loc2Name = match.Groups[3].Value;

                ProcessBetween(name, loc1Name, loc2Name, locations, queueBetween);
            }
        }
    }

    private static void ProcessAbsolute(string name, long x, long y,
        Dictionary<string, (long, long)> locations)
    {
        locations[name] = (x, y);
    }

    private static void ProcessRelative(string name, long dx, long dy, string referenceName,
        Dictionary<string, (long, long)> locations,
        Queue<(string, string, (long, long))> queueRelative)
    {
        // If the referenceName exists in locations, calculate the new location for name
        if (locations.TryGetValue(referenceName, out (long, long) referenceLocation))
        {
            locations[name] = (referenceLocation.Item1 + dx, referenceLocation.Item2 + dy);
        }
        // If the name exists in locations, calculate the new location for referenceName
        else if (locations.TryGetValue(name, out (long, long) currentLocation))
        {
            locations[referenceName] = (currentLocation.Item1 - dx, currentLocation.Item2 - dy);
        }
        else
        {
            queueRelative.Enqueue((name, referenceName, (dx, dy)));
        }
    }

    private static void ProcessBetween(string name, string loc1Name, string loc2Name,
        Dictionary<string, (long, long)> locations,
        Queue<(string, string, string)> queueBetween)
    {

        // If both locations exist, calculate the new location for name
        if (locations.TryGetValue(loc1Name, out (long, long) loc1) && locations.TryGetValue(loc2Name, out (long, long) loc2))
        {
            locations[name] = ((loc1.Item1 + loc2.Item1) / 2, (loc1.Item2 + loc2.Item2) / 2);
        }
        else
        {
            queueBetween.Enqueue((name, loc1Name, loc2Name));
        }
    }

    private static void ProcessInputWithSolver(
    IEnumerable<string> inputs,
    Context context,
    Solver solver,
    List<RealExpr> variables)
    {
        var patternAbsolute = @"(.+) is at (\d+),(\d+)";
        var patternRelative = @"(.+) is ([\+\-]\d+),([\+\-]\d+) from (.+)";
        var patternBetween = @"(.+) is between (.+) and (.+)";
        foreach (var input in inputs)
        {
            if (Regex.IsMatch(input, patternAbsolute))
            {
                var match = Regex.Match(input, patternAbsolute);
                var name = match.Groups[1].Value;
                var x = long.Parse(match.Groups[2].Value);
                var y = long.Parse(match.Groups[3].Value);
                CreateVariable(name, context, variables);

                // A is at (x,y) means A_x = x and A_y = y
                solver.Add(context.MkEq(context.MkRealConst($"{name}_x"), context.MkReal(x)));
                solver.Add(context.MkEq(context.MkRealConst($"{name}_y"), context.MkReal(y)));

            }
            else if (Regex.IsMatch(input, patternRelative))
            {
                var match = Regex.Match(input, patternRelative);
                var name = match.Groups[1].Value;
                var dx = long.Parse(match.Groups[2].Value);
                var dy = long.Parse(match.Groups[3].Value);
                var referenceName = match.Groups[4].Value;
                CreateVariable(name, context, variables);
                CreateVariable(referenceName, context, variables);

                // A is x,y from B means A = B + (x,y)
                solver.Add(context.MkEq(
                    context.MkRealConst($"{name}_x"),
                    context.MkAdd(context.MkRealConst($"{referenceName}_x"), context.MkReal(dx))
                ));
                solver.Add(context.MkEq(
                    context.MkRealConst($"{name}_y"),
                    context.MkAdd(context.MkRealConst($"{referenceName}_y"), context.MkReal(dy))
                ));
            }
            else if (Regex.IsMatch(input, patternBetween))
            {
                var match = Regex.Match(input, patternBetween);
                var name = match.Groups[1].Value;
                var loc1Name = match.Groups[2].Value;
                var loc2Name = match.Groups[3].Value;
                CreateVariable(name, context, variables);
                CreateVariable(loc1Name, context, variables);
                CreateVariable(loc2Name, context, variables);

                // A is between B and C means A = (B + C) / 2
                solver.Add(context.MkEq(
                    context.MkRealConst($"{name}_x"),
                    context.MkDiv(
                        context.MkAdd(context.MkRealConst($"{loc1Name}_x"), context.MkRealConst($"{loc2Name}_x")),
                        context.MkReal(2)
                    )
                ));
                solver.Add(context.MkEq(
                    context.MkRealConst($"{name}_y"),
                    context.MkDiv(
                        context.MkAdd(context.MkRealConst($"{loc1Name}_y"), context.MkRealConst($"{loc2Name}_y")),
                        context.MkReal(2)
                    )
                ));
            }
        }
    }

    private static void CreateVariable(string name, Context context, List<RealExpr> variables)
    {
        if (variables.Any(v => v.ToString() == $"{name}_x"))
        {
            return;
        }
        var variable = (RealExpr)context.MkConst($"{name}_x", context.MkRealSort());
        variables.Add(variable);
        variable = (RealExpr)context.MkConst($"{name}_y", context.MkRealSort());
        variables.Add(variable);
    }
}
