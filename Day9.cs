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
        // var demoCircuit1Closed = this.CloseLoop(demoCircuit1Deduced);
        // this.Print(demoCircuit1Closed);
        // var demoResult = this.GetPrintTime(demoCircuit1Closed);
        // Console.WriteLine("demo result = " + demoResult);

        var circuit = this.ToCircuit(DataHelper.GetLines("day9.txt"));
        var deducedCircuit = this.Deduce(circuit);
        this.Print(deducedCircuit);
        Console.WriteLine();
        
        var closedCircuit = this.CloseLoop(deducedCircuit);
        this.Print(closedCircuit);
        Console.WriteLine();

        // var result = this.GetPrintTime(closedCircuit);
        // Console.WriteLine("result = " + result);
    }

    private char[][] Deduce(char[][] originalCircuit)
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

                if (y < width - 1 && circuit[y + 1][x] == '.')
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

    private char[][] CloseLoop(char[][] originalCircuit)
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

        var todos = new List<(int x, int y)>();
        var height = circuit.Length;
        var width = circuit[0].Length;

        void Process(int x, int y, bool start = false, List<(int x, int y, PossibleWays pw)> set = null)
        {
            if (start)
            {
                set = new List<(int x, int y, PossibleWays pw)>();
            }

            set.Add((x, y, PossibleWays.Parse(circuit, x, y, width, height)));

            if (x < width - 1 && circuit[y][x + 1] == '.')
            {
                Process(x + 1, y, start: false, set);
            }

            if (y < width - 1)
            {
                if (circuit[y + 1][x] == '.')
                {
                    Process(x, y + 1, start: false, set);
                }

                if (x > 0 && circuit[y + 1][x - 1] == '.')
                {
                    Process(x - 1, y + 1, start: false, set);
                }

                if (x < width - 1 && circuit[y + 1][x + 1] == '.')
                {
                    Process(x + 1, y + 1, start: false, set);
                }
            }

            if (start)
            {
                Console.WriteLine($"processing ({x},{y}) with {set.Count} tiles");
                var solutions = FindSolutions(set, new Dictionary<(int x, int y), char>()).ToList();
                Console.WriteLine($"found {solutions.Count} solutions");
            }
        }

        IEnumerable<Dictionary<(int x, int y), char>> FindSolutions(
            IEnumerable<(int x, int y, PossibleWays pw)> set,
            Dictionary<(int x, int y), char> overrides)
        {
            if (!set.Any())
            {
                yield return overrides;
                yield break;
            }

            var trace = set.OrderBy(x => x.pw.PossibleWaysCount).First();

            foreach (var possibleTrace in trace.pw.PossibleTraces())
            {
                var newOverrides = new Dictionary<(int x, int y), char>(overrides);
                newOverrides.Add((trace.x, trace.y), possibleTrace);

                var minX = Math.Max(0, trace.x - 1);
                var maxX = Math.Min(width - 1, trace.x + 1);
                var minY = Math.Max(0, trace.y - 1);
                var maxY = Math.Min(height - 1, trace.y + 1);

                var newSet = set
                    .Where(item => !(item.x == trace.x && item.y == trace.y));

                for (var y = minY; y <= maxY; y++)
                {
                    for (var x = minX; x <= maxX; x++)
                    {
                        if (!newSet.Any(item => item.x == x && item.y == y))
                        {
                            continue;
                        }
                        
                        char? leftTrace = x > 0 ? circuit[y][x - 1] : null;
                        char? rightTrace = x < width - 1 ? circuit[y][x + 1] : null;
                        char? aboveTrace = y > 0 ? circuit[y - 1][x] : null;
                        char? belowTrace = y < height - 1 ? circuit[y + 1][x] : null;

                        if (newOverrides.TryGetValue((x - 1, y), out var leftTraceX))
                        {
                            leftTrace = leftTraceX;
                        }

                        if (newOverrides.TryGetValue((x + 1, y), out var rightTraceX))
                        {
                            rightTrace = rightTraceX;
                        }

                        if (newOverrides.TryGetValue((x, y - 1), out var aboveTraceX))
                        {
                            aboveTrace = aboveTraceX;
                        }

                        if (newOverrides.TryGetValue((x, y + 1), out var belowTraceX))
                        {
                            belowTrace = belowTraceX;
                        }

                        newSet = newSet.Where(item => !(item.x == x && item.y == y));
                        var newPw = PossibleWays.Parse(leftTrace, rightTrace, aboveTrace, belowTrace);
                        newSet = newSet.Append((x, y, newPw));
                    }
                }

                foreach (var solution in FindSolutions(newSet.ToList(), newOverrides))
                {
                    yield return solution;
                }
            }
        }

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (circuit[y][x] == '.')
                {
                    Process(x, y, start: true);
                }
            }
        }

        return circuit;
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
