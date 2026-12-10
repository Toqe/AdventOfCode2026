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
        Console.WriteLine();
        Console.WriteLine(" === part 2 ===");
        Console.WriteLine();

        var demoInput = DataHelper.GetLines("day10demo.txt");
        var demoMaps = this.GetMaps(demoInput);
        var demoResults = this.SolvePart2(demoMaps);
        Console.WriteLine("demo result = " + string.Join(" * ", demoResults));

        var input = DataHelper.GetLines("day10.txt");
        var maps = this.GetMaps(input);
        var results = this.SolvePart2(maps);
        Console.WriteLine("result = " + string.Join(" * ", results));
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

    private List<int> SolvePart2(List<char[][]> maps)
    {
        var result = new List<int>();

        foreach (var map in maps)
        {
            var height = map.Length;
            var width = map[0].Length;
            var robots = new List<(int x, int y)>();
            var shelters = new List<(int x, int y)>();

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (map[y][x] == '@')
                    {
                        robots.Add((x, y));
                    }

                    if (map[y][x] == 'S')
                    {
                        shelters.Add((x, y));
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

            var distanceToShelter = new Dictionary<(int x, int y), int>();

            foreach (var shelter in shelters)
            {
                var todos = new List<(int x, int y, int step)>() { (shelter.x, shelter.y, 0) };

                while (todos.Any())
                {
                    var todo = todos.First();
                    todos.RemoveAt(0);
                    distanceToShelter.Add((todo.x, todo.y), todo.step);

                    foreach (var surroundingPosition in GetSurroundingPositions(todo.x, todo.y))
                    {
                        if (distanceToShelter.ContainsKey((surroundingPosition.x, surroundingPosition.y)))
                        {
                            continue;
                        }

                        if (surroundingPosition.c == '.' || surroundingPosition.c == '@')
                        {
                            todos.Add((surroundingPosition.x, surroundingPosition.y, todo.step + 1));
                        }
                    }
                }
            }

            IEnumerable<List<(int x, int y, int c)>> GetSurroundingPositionLists(List<(int x, int y)> positions)
            {
                for (var i = 0; i < 4; i++)
                {
                    var dx = i == 0 ? -1 : i == 1 ? +1 : 0;
                    var dy = i == 2 ? -1 : i == 3 ? +1 : 0;

                    var result = new List<(int x, int y, int c)>(positions.Count);

                    foreach (var position in positions)
                    {
                        var newX = position.x + dx;
                        var newY = position.y + dy;
                        var newPositionChar = map[newY][newX];
                        var newPosition = (x: newX, y: newY, c: newPositionChar);
                        var allowedChars = new[] { '.', '@', 'S' };

                        if (allowedChars.Contains(newPositionChar))
                        {
                            result.Add(newPosition);
                        }
                        else
                        {
                            result.Add((position.x, position.y, map[position.y][position.x]));
                        }
                    }

                    yield return result;
                }
            }

            int GetHeuristic(List<(int x, int y)> positions)
            {
                var maxDistanceToShelter = 0;

                foreach (var position in positions)
                {
                    maxDistanceToShelter = Math.Max(maxDistanceToShelter, distanceToShelter[position]);
                }

                return maxDistanceToShelter;
            }

            var start = new List<(int x, int y)>(robots);
            var queue = new PriorityQueue<List<(int x, int y)>, int>();
            var bestSteps = new Dictionary<List<(int x, int y)>, int>(new ListComparer());
            var closed = new HashSet<List<(int x, int y)>>(new ListComparer());

            bestSteps[start] = 0;
            queue.Enqueue(start, GetHeuristic(start));

            while (queue.TryDequeue(out var current, out _))
            {
                if (!closed.Add(current))
                {
                    continue;
                }

                var steps = bestSteps[current];

                if (current.All(p => map[p.y][p.x] == 'S'))
                {
                    result.Add(steps);
                    break;
                }

                foreach (var surroundingPositions in GetSurroundingPositionLists(current))
                {
                    var next = surroundingPositions.Select(x => (x.x, x.y)).ToList();
                    var nextSteps = steps + 1;

                    if (closed.Contains(next))
                    {
                        continue;
                    }

                    if (bestSteps.TryGetValue(next, out var known) && known <= nextSteps)
                    {
                        continue;
                    }

                    bestSteps[next] = nextSteps;
                    queue.Enqueue(next, nextSteps + GetHeuristic(next));
                }
            }
        }

        return result;
    }

    private List<char[][]> GetMaps(string[] lines)
    {
        var result = new List<char[][]>();

        var blankLineIndexes = lines
            .Select((l, i) => (l, i))
            .Where(x => string.IsNullOrWhiteSpace(x.l))
            .Select(x => x.i)
            .ToList();

        blankLineIndexes.Add(lines.Length);
        var startIndex = 0;

        foreach (var blankLineIndex in blankLineIndexes)
        {
            var map = lines
                .Select((l, i) => (l, i))
                .Where(x => x.i >= startIndex && x.i < blankLineIndex)
                .Select(x => x.l.ToCharArray())
                .ToArray();

            result.Add(map);

            startIndex = blankLineIndex + 1;
        }

        return result;
    }

    private class ListComparer : IEqualityComparer<List<(int x, int y)>>
    {
        public bool Equals(List<(int x, int y)>? x, List<(int x, int y)>? y)
        {
            if (x.Count != y.Count)
            {
                return false;
            }

            for (var i = 0; i < x.Count; i++)
            {
                if (x[i] != y[i])
                {
                    return false;
                }
            }

            return true;
        }

        public int GetHashCode(List<(int x, int y)> obj)
        {
            var result = 13;

            foreach (var item in obj)
            {
                result *= 97;
                result += item.GetHashCode();
            }

            return result;
        }
    }
}
