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
        this.Print(demoCircuit1);
        var demoCircuit1Deduced = this.Deduce(demoCircuit1);
        this.Print(demoCircuit1Deduced);

        var circuit = this.ToCircuit(DataHelper.GetLines("day9.txt"));
        var deducedCircuit = this.Deduce(circuit);
        var result = this.GetPrintTime(deducedCircuit);
        Console.WriteLine("result = " + result);
    }

    public void Run2()
    {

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

        public static PossibleWays Parse(char[][] circuit, int x, int y, int width, int height)
        {
            var result = new PossibleWays();

            if (x == 0)
            {
                result.LeftPossible = false;
            }
            else
            {
                var leftTrace = circuit[y][x - 1];
                result.LeftPossible = new[] { '#', '|', '7', 'J' }.Contains(leftTrace) != true;
                result.LeftForced = new[] { '-', 'F', 'L' }.Contains(leftTrace);
            }

            if (x == width - 1)
            {
                result.RightPossible = false;
            }
            else
            {
                var rightTrace = circuit[y][x + 1];
                result.RightPossible = new[] { '#', '|', 'F', 'L' }.Contains(rightTrace) != true;
                result.RightForced = new[] { '-', '7', 'J' }.Contains(rightTrace);
            }

            if (y == 0)
            {
                result.UpPossible = false;
            }
            else
            {
                var aboveTrace = circuit[y - 1][x];
                result.UpPossible = new[] { '#', '-', 'L', 'J' }.Contains(aboveTrace) != true;
                result.UpForced = new[] { '|', 'F', '7' }.Contains(aboveTrace);
            }

            if (y == height - 1)
            {
                result.DownPossible = false;
            }
            else
            {
                var belowTrace = circuit[y + 1][x];
                result.DownPossible = new[] { '#', '-', 'F', '7' }.Contains(belowTrace) != true;
                result.DownForced = new[] { '|', 'L', 'J' }.Contains(belowTrace);
            }

            return result;
        }
    }
}
