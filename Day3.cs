using System.Text;

public class Day3
{
    public void Run1()
    {
        var demos = this.GetDemos();

        foreach (var demo in demos)
        {
            Console.WriteLine(demo.map);
            var squareCount = this.GetSquareCount(demo.map);
            Console.WriteLine($"{demo.squareCount} == {squareCount}");
            Console.WriteLine();
        }

        var input = string.Join(Environment.NewLine, DataHelper.GetLines("day3.txt"));
        var result = this.GetSquareCount(input);
        Console.WriteLine("result = " + result);
    }

    public void Run2()
    {
        var demos = this.GetDemos("2");

        foreach (var demo in demos)
        {
            Console.WriteLine(demo.map);
            var squareCount = this.GetSquareCount(demo.map, Mode.CountRotated);
            Console.WriteLine($"{demo.squareCount} == {squareCount}");
            Console.WriteLine();
        }

        var input = string.Join(Environment.NewLine, DataHelper.GetLines("day3.txt"));
        var result = this.GetSquareCount(input, Mode.CountRotated);
        Console.WriteLine("result = " + result);
    }

    private List<(string map, int squareCount)> GetDemos(string fileSuffix = null)
    {
        fileSuffix = fileSuffix ?? string.Empty;
        var demos = new List<(string map, int squareCount)>();
        var demoLines = DataHelper.GetLines($"day3demos{fileSuffix}.txt");
        var currentDemo = new StringBuilder();
        var countLinePrefix = "-> ";

        foreach (var line in demoLines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.StartsWith(countLinePrefix))
            {
                var squareCount = int.Parse(line.Substring(countLinePrefix.Length).Trim());
                demos.Add((currentDemo.ToString(), squareCount));
                currentDemo.Clear();
                continue;
            }

            currentDemo.AppendLine(line);
        }

        return demos;
    }

    private long GetSquareCount(string map, Mode mode = Mode.Normal)
    {
        var result = 0L;

        var mapLines = map.Split(Environment.NewLine);
        var mapDict = new HashSet<(int x, int y)>();

        for (var y = 0; y < mapLines.Length; y++)
        {
            var mapLine = mapLines[y];

            for (var x = 0; x < mapLine.Length; x++)
            {
                if (mapLine[x] == '#')
                {
                    mapDict.Add((x, y));
                }
            }
        }

        var xs = mapDict.Select(key => key.x);
        var ys = mapDict.Select(key => key.y);
        var minX = xs.Min();
        var maxX = xs.Max();
        var minY = ys.Min();
        var maxY = ys.Max();
        var maxRectSize = Math.Min(maxX - minX, maxY - minY);

        foreach (var key in mapDict)
        {
            var x1 = key.x;
            var y1 = key.y;

            var maxI = Math.Min(Math.Min(maxRectSize, maxX - x1), maxY - y1);

            for (var i = 1; i <= maxI; i++)
            {
                var maxK = mode == Mode.Normal 
                    ? 0 
                    : maxX - x1 + maxY - y1;

                for (var k = 0; k <= maxK; k++)
                {
                    if (!mapDict.Contains((x1 + i, y1 + k)))
                    {
                        continue;
                    }

                    if (!mapDict.Contains((x1 - k, y1 + i)))
                    {
                        continue;
                    }

                    if (!mapDict.Contains((x1 + i - k, y1 + i + k)))
                    {
                        continue;
                    }

                    result++;
                }
            }
        }

        return result;
    }

    private enum Mode
    {
        Normal = 0,
        CountRotated = 1,
    }
}
