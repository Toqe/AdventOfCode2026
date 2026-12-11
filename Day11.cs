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
        var outputs = Enumerable.Repeat(output, 1);

        for (var i = instructions.Count - 1; i >= 0; i--)
        {
            outputs = instructions[i].WhatProduces(outputs).ToHashSet();
            Console.WriteLine(string.Join(" ", outputs.ToHashSet().OrderBy(x => x)));
            Console.WriteLine();
        }

        return outputs.ToHashSet().Count;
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

        public IEnumerable<long> WhatProduces(IEnumerable<long> outputs)
        {
            return this.InstructionType switch
            {
                InstructionType.Add => outputs.Select(x => x - this.Value),
                InstructionType.AddIf => outputs.Select(x => x - this.Value).Where(this.MatchesCondition)
                    .Concat(outputs.Where(x => !this.MatchesCondition(x))),
                InstructionType.Subtract => outputs.Select(x => this.Value - x),
                InstructionType.SubtractIf => outputs.Select(x => this.Value - x).Where(this.MatchesCondition)
                    .Concat(outputs.Where(x => !this.MatchesCondition(x))),
                _ => throw new InvalidOperationException("unknown instruction: " + this),
            };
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
