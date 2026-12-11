using AdventOfCode.Core;
using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.Text;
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
        long answer = 0;



        return answer;
    }

    private Instruction? ParseInstruction(string input)
    {
        //Console.WriteLine($"Parsing instruction: {input}");
        // Parsing logic here
        Instruction instruction;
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
    private record Condition(bool greaterThan, long number);
}
