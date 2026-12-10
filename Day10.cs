public class Day10
{
    public void Run1()
    {
        var demoInput = DataHelper.GetLines("day10demo.txt");
        var demoMaps = this.GetMaps(demoInput);
        var demoResults = this.Solve(demoMaps);
        Console.WriteLine("demo result = " + string.Join(" * ", demoResults));

        var input = DataHelper.GetLines("day10.txt");
        var maps = this.GetMaps(input);
        var results = this.Solve(maps);
        Console.WriteLine("result = " + string.Join(" * ", results));
    }

    public void Run2()
    {
        
    }

    private List<int> Solve(List<char[][]> maps)
    {
        var result = new List<int>();

        foreach (var map in maps)
        {
            var height = map.Length;
            var width = map[0].Length;
            var robots = new List<(int x, int y)>();
            var mapResult = 0;

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (map[y][x] == '@')
                    {
                        robots.Add((x,y));
                    }
                }
            }

            IEnumerable<(int x, int y, char c)> GetSurroundingPositions(int x, int y)
            {
                yield return (x - 1, y, map[y][x - 1]);
                yield return (x + 1, y, map[y][x + 1]);
                yield return (x, y - 1, map[y - 1][x]);
                yield return (x, y + 1, map[y + 1][x]);
            }

            var visited = new HashSet<(int x, int y)>();

            foreach (var robot in robots)
            {
                if (robot == (19,1))
                {
                    Console.WriteLine();
                }

                var todos = new List<(int x, int y, int step)>() { (robot.x, robot.y, 0) };

                while (todos.Any())
                {
                    var todo = todos.First();
                    todos.RemoveAt(0);
                    visited.Add((todo.x, todo.y));
                    var foundShelter = false;

                    foreach (var surroundingPosition in GetSurroundingPositions(todo.x, todo.y))
                    {
                        if (visited.Contains((surroundingPosition.x, surroundingPosition.y)))
                        {
                            continue;
                        }

                        if (surroundingPosition.c == 'S')
                        {
                            mapResult += todo.step + 1;
                            foundShelter = true;
                            break;
                        }

                        if (surroundingPosition.c == '.')
                        {
                            todos.Add((surroundingPosition.x, surroundingPosition.y, todo.step + 1));
                        }
                    }

                    if (foundShelter)
                    {
                        break;
                    }
                }
            }

            result.Add(mapResult);
        }

        return result;
    }

    private List<char[][]> GetMaps(string[] lines)
    {
        var result = new List<char[][]>();

        var blankLineIndexes = lines
            .Select((l,i) => (l,i))
            .Where(x => string.IsNullOrWhiteSpace(x.l))
            .Select(x => x.i)
            .ToList();

        blankLineIndexes.Add(lines.Length);
        var startIndex = 0;

        foreach (var blankLineIndex in blankLineIndexes)
        {
            var map = lines
                .Select((l,i) => (l,i))
                .Where(x => x.i >= startIndex && x.i < blankLineIndex)
                .Select(x => x.l.ToCharArray())
                .ToArray();

            result.Add(map);

            startIndex = blankLineIndex + 1;
        }

        return result;
    }
}
