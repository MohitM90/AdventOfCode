using AdventOfCode.Core;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

internal class Day11 : BaseDay<long>
{
    private string pattern1 = @"acc = acc \+ (\-?\d+)(?: if acc ([\<\>]) (\-?\d+))?";
    private string pattern2 = @"acc = (\-?\d+) - acc(?: if acc ([\<\>]) (\-?\d+))?";

    public override async Task<long> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n");
        long answer = 2026;
        foreach (var input in inputs)
        {
            var instruction = ParseInstruction(input);
            if (instruction == null)
            {
                throw new InvalidOperationException($"Invalid instruction: {input}");
            }
            if (instruction.add)
            {
                long number = instruction.number;
                if (instruction.condition == null)
                {
                    answer += number;
                    continue;
                }
                if (instruction.condition.greaterThan)
                {
                    if (answer > instruction.condition.number)
                    {
                        answer += number;
                    }
                }
                else
                {
                    if (answer < instruction.condition.number)
                    {
                        answer += number;
                    }
                }
            }
            else
            {
                long number = instruction.number;
                if (instruction.condition == null)
                {
                    answer = number - answer;
                    continue;
                }
                if (instruction.condition.greaterThan)
                {
                    if (answer > instruction.condition.number)
                    {
                        answer = number - answer;
                    }
                }
                else
                {
                    if (answer < instruction.condition.number)
                    {
                        answer = number - answer;
                    }
                }

            }
        }



        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        var inputs = data.Split("\r\n");
        
        var instructions = new List<Instruction>();
        foreach (var input in inputs)
        {
            var instruction = ParseInstruction(input);
            if (instruction == null)
            {
                throw new InvalidOperationException($"Invalid instruction: {input}");
            }
            instructions.Add(instruction);

        }

        var validIds = new List<Range>()
        {
            new(2026, 2026)
        };
        for (int i = instructions.Count - 1; i >= 0; i--)
        {
            var instruction = instructions[i];

            if (instruction.condition == null)
            {
                validIds = [.. validIds.Select(x => instruction.add ? new Range(x.A - instruction.number, x.B - instruction.number) : new Range(instruction.number - x.A, instruction.number - x.B))];
                continue;
            }

            var tmpValidIds = new List<Range>();
            foreach (var validId in validIds)
            {
                tmpValidIds.AddRange(instruction.condition.GetNotSatisfyingRanges(validId));
                var ranges = instruction.condition.GetSatisfyingRanges(validId);
                if (instruction.add)
                {
                    var number = new Range(validId.A - instruction.number, validId.B - instruction.number);
                    var qualifiedRanges = instruction.condition.GetSatisfyingRanges(number);
                    tmpValidIds.AddRange(qualifiedRanges);
                }
                else
                {
                    var number = new Range(instruction.number - validId.A, instruction.number - validId.B);
                    var qualifiedRanges = instruction.condition.GetSatisfyingRanges(number);
                    tmpValidIds.AddRange(qualifiedRanges);
                }
            }
            validIds = tmpValidIds.Distinct().OrderBy(x => x.A).ToList();

            // minimize the ranges by merging adjacent ones
            var minimizedRanges = new List<Range>();
            foreach (var range in validIds)
            {
                if (minimizedRanges.Count == 0)
                {
                    minimizedRanges.Add(range);
                    continue;
                }
                var lastRange = minimizedRanges.Last();
                var mergedRanges = lastRange.Merge(range);
                if (mergedRanges.Count() == 1)
                {
                    minimizedRanges[minimizedRanges.Count - 1] = mergedRanges.First();
                }
                else
                {
                    minimizedRanges.Add(range);
                }
            }
            validIds = minimizedRanges;
        }

        long answer = validIds.Sum(x => x.B - x.A + 1);
        return answer;
    }

    private Instruction? ParseInstruction(string input)
    {
        if (Regex.IsMatch(input, pattern1))
        {
            var match = Regex.Match(input, pattern1);
            long number = long.Parse(match.Groups[1].Value);
            Condition? condition = null;
            if (match.Groups[2].Success)
            {
                bool greaterThan = match.Groups[2].Value == ">";
                long conditionNumber = long.Parse(match.Groups[3].Value);
                condition = new Condition(greaterThan, conditionNumber);
            }
            return new Instruction(number, true, condition);
        }
        else if (Regex.IsMatch(input, pattern2))
        {
            var match = Regex.Match(input, pattern2);
            long number = long.Parse(match.Groups[1].Value);
            Condition? condition = null;
            if (match.Groups[2].Success)
            {
                bool greaterThan = match.Groups[2].Value == ">";
                long conditionNumber = long.Parse(match.Groups[3].Value);
                condition = new Condition(greaterThan, conditionNumber);
            }
            return new Instruction(number, false, condition);
        }
        else
        {
            throw new InvalidOperationException($"Invalid instruction format: {input}");
        }
    }

    private record Instruction(long number, bool add, Condition? condition);
    private record Condition(bool greaterThan, long number)
    {
        public bool IsSatisfied(long value)
        {
            return greaterThan ? value > number : value < number;
        }

        public IEnumerable<Range> GetNotSatisfyingRanges(Range range)
        {
            if (greaterThan)
            {
                if (range.B <= number)
                {
                    return new List<Range> { range };
                }
                else if (range.A > number)
                {
                    return Enumerable.Empty<Range>();
                }
                else
                {
                    return new List<Range> { new Range(range.A, number) };
                }
            }
            else
            {
                if (range.A >= number)
                {
                    return new List<Range> { range };
                }
                else if (range.B < number)
                {
                    return Enumerable.Empty<Range>();
                }
                else
                {
                    return new List<Range> { new Range(number, range.B) };
                }
            }
        }

        public IEnumerable<Range> GetSatisfyingRanges(Range range)
        {
            if (greaterThan)
            {
                if (range.B <= number)
                {
                    return Enumerable.Empty<Range>();
                }
                else if (range.A > number)
                {
                    return new List<Range> { range };
                }
                else
                {
                    return new List<Range> { new Range(number + 1, range.B) };
                }
            }
            else
            {
                if (range.A >= number)
                {
                    return Enumerable.Empty<Range>();
                }
                else if (range.B < number)
                {
                    return new List<Range> { range };
                }
                else
                {
                    return new List<Range> { new Range(range.A, number - 1) };
                }
            }
        }
    }

    private record Range
    {
        public long A { get; init; }
        public long B { get; init; }

        public Range(long a, long b)
        {
            if (a > b)
            {
                A = b;
                B = a;
            } 
            else
            {
                A = a;
                B = b;
            }
        }
        public IEnumerable<Range> Merge(Range other)
        {
            if (this.B + 1 == other.A)
            {
                return new List<Range> { new Range(this.A, other.B) };
            }
            else if (other.B + 1 == this.A)
            {
                return new List<Range> { new Range(other.A, this.B) };
            }
            else
            {
                return new List<Range> { this, other };
            }
        }
    }
    
}
