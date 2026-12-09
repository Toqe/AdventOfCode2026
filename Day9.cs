using System.Diagnostics;

public class Day9
{
    private const string demoCircuit1Input = @"...#..
......
F...F.
L..7..
......
...#..";

    private const string demoCircuit1CompletedInput = @"F-7#F7
L.....
F..JF.
L..7..
F.....
L-J#LJ";

    private const string demoCircuit2Input = @"F-7
|#|
L-J";

    private const string demoCircuit3Input = @"..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
..........";

    private const string demoCircuit3CompletedInput = @"F7F-.....7
|||F..|L..
..||FJL-..
...LJF-..J
L..7#L..-7
F..JF-.F7|
|F7#L..|||
|||F...JLJ
||||..---7
LJLJL----J";

    public void Run1()
    {
        var demoCircuit2 = this.ToCircuit(demoCircuit2Input.Split(Environment.NewLine));
        Console.WriteLine("50104 = " + this.GetPrintTime(demoCircuit2));
        var demoCircuit3Completed = this.ToCircuit(demoCircuit3CompletedInput.Split(Environment.NewLine));
        Console.WriteLine("1853455 = " + this.GetPrintTime(demoCircuit3Completed));

        var demoCircuit1 = this.ToCircuit(demoCircuit1Input.Split(Environment.NewLine));
        var demoCircuit1Completed = this.ToCircuit(demoCircuit1CompletedInput.Split(Environment.NewLine));
        // this.Print(demoCircuit1);
        var demoCircuit1Deduced = this.Deduce(demoCircuit1);
        // this.Print(demoCircuit1Deduced);

        var circuit = this.ToCircuit(DataHelper.GetLines("day9.txt"));
        var deducedCircuit = this.Deduce(circuit);
        var result = this.GetPrintTime(deducedCircuit);
        // this.Print(deducedCircuit);
        // Console.WriteLine("result = " + result);
    }

    public void Run2()
    {
        Console.WriteLine();
        Console.WriteLine(" === part 2 ===");
        Console.WriteLine();

        var demoCircuit1 = this.ToCircuit(demoCircuit1Input.Split(Environment.NewLine));
        var demoCircuit1Deduced = this.Deduce(demoCircuit1);
        this.Print(demoCircuit1Deduced);
        var demoCircuit1Closed = this.CloseLoop(demoCircuit1Deduced);
        this.Print(demoCircuit1Closed);
        var demoResult = this.GetPrintTime(demoCircuit1Closed);
        Console.WriteLine("demo result = " + demoResult);

        var demoCircuit3 = this.ToCircuit(demoCircuit3Input.Split(Environment.NewLine));
        var demoCircuit3Deduced = this.Deduce(demoCircuit3);
        this.Print(demoCircuit3Deduced);
        var demoCircuit3Closed = this.CloseLoop(demoCircuit3Deduced);
        this.Print(demoCircuit3Closed);
        var demoResult3 = this.GetPrintTime(demoCircuit3Closed);
        Console.WriteLine("demo result 3 = " + demoResult3);

        var circuit = this.ToCircuit(DataHelper.GetLines("day9.txt"));
        var deducedCircuit = this.Deduce(circuit);
        this.Print(deducedCircuit);
        Console.WriteLine();
        
        var closedCircuit = this.CloseLoop(deducedCircuit);
        this.Print(closedCircuit);
        Console.WriteLine();

        var result = this.GetPrintTime(closedCircuit);
        Console.WriteLine("result = " + result);
    }

    private char[][] Deduce(char[][] originalCircuit)
    {
        var circuit = this.Copy(originalCircuit);
        var todos = new List<(int x, int y)>();
        var height = circuit.Length;
        var width = circuit[0].Length;

        void Process(int x, int y)
        {
            if (circuit[y][x] == '#')
            {
                return;
            }

            var possibleWays = PossibleWays.Parse(circuit, x, y, width, height);
            var deducedTrace = possibleWays.DeducedTrace;

            if (deducedTrace.HasValue)
            {
                circuit[y][x] = deducedTrace.Value;

                if (x > 0 && circuit[y][x - 1] == '.')
                {
                    todos.Add((x - 1, y));
                }

                if (x < width - 1 && circuit[y][x + 1] == '.')
                {
                    todos.Add((x + 1, y));
                }

                if (y > 0 && circuit[y - 1][x] == '.')
                {
                    todos.Add((x, y - 1));
                }

                if (y < height - 1 && circuit[y + 1][x] == '.')
                {
                    todos.Add((x, y + 1));
                }
            }
        }

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                Process(x, y);
            }
        }

        while (todos.Any())
        {
            var todo = todos[0];
            todos.RemoveAt(0);
            Process(todo.x, todo.y);
        }

        return circuit;
    }

    private char[][] Copy(char[][] originalCircuit)
    {
        var circuit = new char[originalCircuit.Length][];

        for (var y = 0; y < originalCircuit.Length; y++)
        {
            circuit[y] = new char[originalCircuit[y].Length];

            for (var x = 0; x < originalCircuit[y].Length; x++)
            {
                circuit[y][x] = originalCircuit[y][x];
            }
        }

        return circuit;
    }

    private char[][] CloseLoop(char[][] originalCircuit)
    {
        var circuit = new char[originalCircuit.Length][];
        int loopTarget = 0;

        for (var y = 0; y < originalCircuit.Length; y++)
        {
            circuit[y] = new char[originalCircuit[y].Length];

            for (var x = 0; x < originalCircuit[y].Length; x++)
            {
                circuit[y][x] = originalCircuit[y][x];
                loopTarget += circuit[y][x] == '#' ? 0 : 1;
            }
        }

        var height = circuit.Length;
        var width = circuit[0].Length;

        (Outcome outcome, char[][] circuit) TestCircuits(char[][] circuit, int maxDepth)
        {
            var somethingChanged = false;

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (circuit[y][x] == '.')
                    {
                        char[][] withoutSmallLoop = null;
                        var openCount = 0;

                        foreach (var trace in PossibleWays.Parse(circuit, x, y, width, height).PossibleTraces())
                        {
                            var copy = this.Copy(circuit);
                            copy[y][x] = trace;
                            var deducedCopy = this.Deduce(copy);

                            if (this.HasDeadCell(deducedCopy, width, height))
                            {
                                continue;
                            }

                            if (maxDepth > 1)
                            {
                                var inner = TestCircuits(deducedCopy, maxDepth - 1);

                                if (inner.outcome == Outcome.Contradiction)
                                {
                                    continue;
                                }

                                if (inner.outcome == Outcome.Solved)
                                {
                                    return inner;
                                }

                                if (inner.outcome == Outcome.Progress)
                                {
                                    deducedCopy = inner.circuit;
                                }
                            }

                            var loop = this.CountLoop(deducedCopy, x, y);

                            if (loop == loopTarget)
                            {
                                return (Outcome.Solved, deducedCopy);
                            }

                            if (loop == null)
                            {
                                openCount++;
                                withoutSmallLoop = deducedCopy;
                            }
                        }

                        if (openCount == 0)
                        {
                            return (Outcome.Contradiction, circuit);
                        }

                        if (openCount == 1)
                        {
                            circuit = withoutSmallLoop;
                            somethingChanged = true;
                        }
                    }
                }
            }

            return (somethingChanged ? Outcome.Progress : Outcome.NoProgress, circuit);
        }

        const int maxDepth = 3;
        var depth = 1;

        while (true)
        {
            var result = TestCircuits(circuit, depth);

            switch (result.outcome)
            {
                case Outcome.Solved:
                    return result.circuit;
                case Outcome.Progress:
                    circuit = result.circuit;
                    depth = 1;
                    break;
                case Outcome.NoProgress:
                    // testing single traces doesn't get us further, test combinations of multiple traces
                    if (depth == maxDepth)
                    {
                        this.Print(circuit);
                        throw new InvalidOperationException($"no progress at depth {maxDepth}");
                    }

                    depth++;
                    break;
                case Outcome.Contradiction:
                    throw new InvalidOperationException("input circuit has no valid solution");
            }
        }
    }

    private enum Outcome
    {
        Solved,
        Progress,
        NoProgress,
        Contradiction,
    }

    private bool HasDeadCell(char[][] circuit, int width, int height)
    {
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (circuit[y][x] == '.' && !PossibleWays.Parse(circuit, x, y, width, height).PossibleTraces().Any())
                {
                    return true;
                }
            }
        }

        return false;
    }

    private int? CountLoop(char[][] circuit, int x, int y)
    {
        var visited = new HashSet<(int x, int y)>();
        var lastX = x - 1;
        var lastY = y;
        
        while(true)
        {
            if (visited.Contains((x,y)))
            {
                return visited.Count;
            }

            visited.Add((x,y));

            var prevX = x;
            var prevY = y;

            switch (circuit[y][x])
            {
                case '7': if (lastX < x) y++; else x--; break;
                case 'F': if (lastX > x) y++; else x++; break;
                case 'L': if (lastX > x) y--; else x++; break;
                case 'J': if (lastX < x) y--; else x--; break;
                case '-': if (lastX < x) x++; else x--; break;
                case '|': if (lastY < y) y++; else y--; break;
                default: return null;
            }

            lastX = prevX;
            lastY = prevY;
        }
    }

    private char[][] ToCircuit(string[] lines)
    {
        return lines.Select(x => x.ToCharArray()).ToArray();
    }

    private void Print(char[][] circuit)
    {
        for (var y = 0; y < circuit.Length; y++)
        {
            for (var x = 0; x < circuit[y].Length; x++)
            {
                var trace = circuit[y][x];
                Console.Write(trace);
            }

            Console.WriteLine();
        }
    }

    private long GetPrintTime(char[][] circuit)
    {
        long result = 0;

        for (var y = 0; y < circuit.Length; y++)
        {
            for (var x = 0; x < circuit[y].Length; x++)
            {
                var positionFactor = 1 + y + (1000 * x);
                var trace = circuit[y][x];

                var traceCost = trace switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0,
                };

                result += traceCost * positionFactor;
            }
        }

        return result;
    }

    private class PossibleWays
    {
        public bool UpPossible { get; set; } = true;

        public bool UpForced { get; set; } = false;

        public bool DownPossible { get; set; } = true;

        public bool DownForced { get; set; } = false;

        public bool LeftPossible { get; set; } = true;

        public bool LeftForced { get; set; } = false;

        public bool RightPossible { get; set; } = true;

        public bool RightForced { get; set; } = false;

        public int PossibleWaysCount
            => (this.UpPossible ? 1 : 0)
            + (this.DownPossible ? 1 : 0)
            + (this.LeftPossible ? 1 : 0)
            + (this.RightPossible ? 1 : 0);

        public char? DeducedTrace
        {
            get
            {
                if (this.UpPossible && this.LeftPossible && !this.DownPossible && !this.RightPossible)
                {
                    return 'J';
                }

                if (!this.UpPossible && this.LeftPossible && this.DownPossible && !this.RightPossible)
                {
                    return '7';
                }

                if (!this.UpPossible && !this.LeftPossible && this.DownPossible && this.RightPossible)
                {
                    return 'F';
                }

                if (this.UpPossible && !this.LeftPossible && !this.DownPossible && this.RightPossible)
                {
                    return 'L';
                }

                if (this.UpPossible && !this.LeftPossible && this.DownPossible && !this.RightPossible)
                {
                    return '|';
                }

                if (!this.UpPossible && this.LeftPossible && !this.DownPossible && this.RightPossible)
                {
                    return '-';
                }

                if (this.UpForced && this.LeftForced && !this.DownForced && !this.RightForced)
                {
                    return 'J';
                }

                if (!this.UpForced && this.LeftForced && this.DownForced && !this.RightForced)
                {
                    return '7';
                }

                if (!this.UpForced && !this.LeftForced && this.DownForced && this.RightForced)
                {
                    return 'F';
                }

                if (this.UpForced && !this.LeftForced && !this.DownForced && this.RightForced)
                {
                    return 'L';
                }

                if (this.UpForced && !this.LeftForced && this.DownForced && !this.RightForced)
                {
                    return '|';
                }

                if (!this.UpForced && this.LeftForced && !this.DownForced && this.RightForced)
                {
                    return '-';
                }

                return null;
            }
        }

        public IEnumerable<char> PossibleTraces()
        {
            if (this.UpPossible && this.RightPossible)
            {
                yield return 'L';
            }

            if (this.UpPossible && this.LeftPossible && !this.DownForced && !this.RightForced)
            {
                yield return 'J';
            }

            if (this.DownPossible && this.RightPossible && !this.UpForced && !this.LeftForced)
            {
                yield return 'F';
            }

            if (this.DownPossible && this.LeftPossible && !this.UpForced && !this.RightForced)
            {
                yield return '7';
            }

            if (this.UpPossible && this.DownPossible && !this.LeftForced && !this.RightForced)
            {
                yield return '|';
            }

            if (this.LeftPossible && this.RightPossible && !this.UpForced && !this.DownForced)
            {
                yield return '-';
            }
        }

        public static PossibleWays Parse(char[][] circuit, int x, int y, int width, int height)
        {
            return Parse(
                x == 0 ? null : circuit[y][x - 1],
                x == width - 1 ? null : circuit[y][x + 1],
                y == 0 ? null : circuit[y - 1][x],
                y == height - 1 ? null : circuit[y + 1][x]
            );
        }

        public static PossibleWays Parse(char? leftTrace, char? rightTrace, char? aboveTrace, char? belowTrace)
        {
            var result = new PossibleWays();

            if (leftTrace == null)
            {
                result.LeftPossible = false;
            }
            else
            {
                result.LeftPossible = new char?[] { '#', '|', '7', 'J' }.Contains(leftTrace) != true;
                result.LeftForced = new char?[] { '-', 'F', 'L' }.Contains(leftTrace);
            }

            if (rightTrace == null)
            {
                result.RightPossible = false;
            }
            else
            {
                result.RightPossible = new char?[] { '#', '|', 'F', 'L' }.Contains(rightTrace) != true;
                result.RightForced = new char?[] { '-', '7', 'J' }.Contains(rightTrace);
            }

            if (aboveTrace == null)
            {
                result.UpPossible = false;
            }
            else
            {
                result.UpPossible = new char?[] { '#', '-', 'L', 'J' }.Contains(aboveTrace) != true;
                result.UpForced = new char?[] { '|', 'F', '7' }.Contains(aboveTrace);
            }

            if (belowTrace == null)
            {
                result.DownPossible = false;
            }
            else
            {
                result.DownPossible = new char?[] { '#', '-', 'F', '7' }.Contains(belowTrace) != true;
                result.DownForced = new char?[] { '|', 'L', 'J' }.Contains(belowTrace);
            }

            return result;
        }
    }
}
