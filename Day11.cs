using System.Text.RegularExpressions;

public class Day11
{
    public void Run1()
    {
        var demoInput = DataHelper.GetLines("day11demo.txt");
        var demoInstructions = demoInput.Select(x => Instruction.Parse(x)).ToList();
        var demoResult = this.Eval(2026, demoInstructions);
        Console.WriteLine("demo result = " + demoResult);

        var input = DataHelper.GetLines("day11.txt");
        var instructions = input.Select(x => Instruction.Parse(x)).ToList();
        var result = this.Eval(2026, instructions);
        Console.WriteLine("result = " + result);
    }

    public void Run2()
    {
        var demoInput = DataHelper.GetLines("day11demo.txt");
        var demoInstructions = demoInput.Select(x => Instruction.Parse(x)).ToList();
        var demoResult = this.ReverseEval(2026, demoInstructions);
        Console.WriteLine("demo result = " + demoResult);

        var input = DataHelper.GetLines("day11.txt");
        var instructions = input.Select(x => Instruction.Parse(x)).ToList();
        var result = this.ReverseEval(2026, instructions);
        Console.WriteLine("result = " + result);
    }

    private long Eval(long input, List<Instruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            input = instruction.Eval(input);
        }

        return input;
    }

    private long ReverseEval(long output, List<Instruction> instructions)
    {
        var outputs = Enumerable.Repeat((output, output), 1);

        for (var i = instructions.Count - 1; i >= 0; i--)
        {
            outputs = instructions[i].WhatProduces(outputs).ToHashSet();
            outputs = this.ConsolidateIntervals(outputs);
            Console.WriteLine("(" + i + ") " + instructions[i] + " -> " + outputs.Count());
            // Console.WriteLine(string.Join(" ", outputs));
            // Console.WriteLine();
        }

        return this.Count(outputs);
    }

    private long Count(IEnumerable<(long min, long max)> intervals)
    {
        var result = 0L;

        foreach (var interval in intervals)
        {
            result += interval.max - interval.min + 1;
        }

        return result;
    }

    private IEnumerable<(long min, long max)> ConsolidateIntervals(IEnumerable<(long min, long max)> intervals)
    {
        var list = intervals
            .Select(FixInterval)
            .OrderBy(x => x)
            .ToList();

        for (var i = list.Count - 1; i > 0; i--)
        {
            if (list[i - 1].max >= list[i].min - 1)
            {
                var min = list[i - 1].min;
                var max = list[i].max;
                list.RemoveAt(i);
                list[i - 1] = (min, max);
            }
        }

        return list;
    }

    private static (long min, long max) FixInterval((long min, long max) interval)
    {
        return (Math.Min(interval.min, interval.max), Math.Max(interval.min, interval.max));
    }

    private enum InstructionType
    {
        Unknown = 0,
        Add,
        AddIf,
        Subtract,
        SubtractIf,
    }

    private enum ConditionType
    {
        Unknown = 0,
        LessThan,
        GreaterThan,
    }

    private class Instruction
    {
        public InstructionType InstructionType { get; set; }

        public long Value { get; set; }

        public ConditionType ConditionType { get; set; }

        public long ConditionValue { get; set; }

        public long Eval(long input)
        {
            return this.InstructionType switch
            {
                InstructionType.Add => input + this.Value,
                InstructionType.AddIf => this.MatchesCondition(input) ? input + this.Value : input,
                InstructionType.Subtract => this.Value - input,
                InstructionType.SubtractIf => this.MatchesCondition(input) ? this.Value - input : input,
                _ => throw new InvalidOperationException($"Unknown InstructionType {this.InstructionType}"),
            };
        }

        private bool MatchesCondition(long input)
        {
            return (this.ConditionType == ConditionType.LessThan && input < this.ConditionValue)
                || (this.ConditionType == ConditionType.GreaterThan && input > this.ConditionValue);
        }

        public IEnumerable<(long min, long max)> WhatProduces(IEnumerable<(long min, long max)> outputs)
        {
            return this.InstructionType switch
            {
                InstructionType.Add or InstructionType.Subtract => outputs.Select(x => (this.ReverseUnconditionalEval(x.min), ReverseUnconditionalEval(x.max))),
                InstructionType.AddIf or InstructionType.SubtractIf => outputs.SelectMany(x => this.HandleReverseIf(x)),
                _ => throw new InvalidOperationException("unknown instruction: " + this),
            };
        }

        private long ReverseUnconditionalEval(long x)
        {
            return this.InstructionType switch
            {
                InstructionType.Add or InstructionType.AddIf => x - this.Value,
                InstructionType.Subtract or InstructionType.SubtractIf => this.Value - x,
                _ => throw new InvalidOperationException("unknown instruction: " + this),
            };
        }

        private IEnumerable<(long min, long max)> HandleReverseIf((long min, long max) x)
        {
            var minMatchesCondition = this.MatchesCondition(x.min);

            if (minMatchesCondition != this.MatchesCondition(x.max))
            {
                if (!minMatchesCondition)
                {
                    yield return (x.min, this.ConditionValue);
                } 
                else
                {
                    yield return (this.ConditionValue, x.max);
                }
            } 
            else
            {
                if (!minMatchesCondition)
                {
                    yield return x;
                }
            }

            var transformedMinMatchesCondition = this.MatchesCondition(this.ReverseUnconditionalEval(x.min));

            if (transformedMinMatchesCondition != this.MatchesCondition(this.ReverseUnconditionalEval(x.max)))
            {
                if (transformedMinMatchesCondition)
                {
                    yield return (this.ReverseUnconditionalEval(x.min), this.ReverseUnconditionalEval(this.ConditionValue));
                } 
                else
                {
                    yield return (this.ReverseUnconditionalEval(this.ConditionValue), this.ReverseUnconditionalEval(x.max));
                }
            }
            else
            {
                if (transformedMinMatchesCondition)
                {
                    yield return (this.ReverseUnconditionalEval(x.min), this.ReverseUnconditionalEval(x.max));
                }
            }
        }

        public override string ToString()
        {
            return $"{this.InstructionType} {this.Value} {this.ConditionType} {this.ConditionValue}";
        }

        public static Instruction Parse(string line)
        {
            var result = new Instruction();
            var addMatch = Regex.Match(line, @"^acc = acc \+ (-?[0-9]+)(?: if acc ([<>]) (-?[0-9]+))?$");
            var subtractMatch = Regex.Match(line, @"^acc = (-?[0-9]+) - acc(?: if acc ([<>]) (-?[0-9]+))?$");

            var match = addMatch.Success ? addMatch : subtractMatch.Success ? subtractMatch : null;

            if (match == null)
            {
                throw new InvalidOperationException("Could not parse line: " + line);
            }

            var hasCondition = match.Groups[2].Success;

            result.InstructionType = addMatch.Success
                ? (hasCondition ? InstructionType.AddIf : InstructionType.Add)
                : (hasCondition ? InstructionType.SubtractIf : InstructionType.Subtract);

            result.Value = long.Parse(match.Groups[1].Value);

            if (hasCondition)
            {
                result.ConditionType = match.Groups[2].Value == "<" ? ConditionType.LessThan : ConditionType.GreaterThan;
                result.ConditionValue = long.Parse(match.Groups[3].Value);
            }

            return result;
        }
    }
}
