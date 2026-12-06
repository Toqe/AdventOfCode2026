using System.Text;

public class Day6
{
    public void Run1()
    {
        {
            var demoInput = DataHelper.GetLines("day6demo.txt");
            var demoGraph = this.BuildGraph(demoInput);

            while (this.GetGraphInnerNodes(demoGraph).Count > 1)
            {
                this.PruneOuterNodes(demoGraph);
            }

            Console.WriteLine("demo result = " + this.GetGraphInnerNodes(demoGraph).First().Key);
        }

        {
            var input = DataHelper.GetLines("day6.txt");
            var graph = this.BuildGraph(input);

            while (this.GetGraphInnerNodes(graph).Count > 1)
            {
                this.PruneOuterNodes(graph);
            }

            Console.WriteLine("result = " + this.GetGraphInnerNodes(graph).First().Key);
        }
    }

    public void Run2()
    {
        {
            var demoLightPositions = new Dictionary<long, (long x, long y)>
            {
                { 1, (11, 20) },
                { 2, (10, 22) },
                { 3, (12, 20) },
            };

            var demoInput = DataHelper.GetLines("day6demo.txt");
            var demoGraph = this.BuildGraph(demoInput);

            //var demoMap = this.Map(demoGraph, demoLightPositions);
            //this.WriteMapToFile(demoMap, @"c:\temp\day6-demo-map.txt");
            //var pos = demoMap.FirstOrDefault(x => x.Value == 7).Key;
            //Console.WriteLine("demo position of 7 is " + pos);

            Console.WriteLine("demo d1 = " + this.GetGraphDistance(demoGraph, 1, 7));
            Console.WriteLine("demo d2 = " + this.GetGraphDistance(demoGraph, 2, 7));
            Console.WriteLine("demo d3 = " + this.GetGraphDistance(demoGraph, 3, 7));
        }

        {
            var lightPositions = new Dictionary<long, (long x, long y)>
            {
                { 1, (47, 30) },
                { 2, (29, 59) },
                { 3, (56, 35) },
            };

            var input = DataHelper.GetLines("day6.txt");
            var graph = this.BuildGraph(input);

            //var map = this.Map(graph, lightPositions);
            //this.WriteMapToFile(map, @"c:\temp\day6-map.txt");
            //var pos = map.FirstOrDefault(x => x.Value == 2026).Key;
            //Console.WriteLine("demo position of 2026 is " + pos);

            Console.WriteLine("d1 = " + this.GetGraphDistance(graph, 1, 2026));
            Console.WriteLine("d2 = " + this.GetGraphDistance(graph, 2, 2026));
            Console.WriteLine("d3 = " + this.GetGraphDistance(graph, 3, 2026));

            // then solve the system
            //   |x1 - x2026| + |y1 - y2026| = d1
            //   |x2 - x2026| + |y2 - y2026| = d2
            //   |x3 - x2026| + |y3 - y2026| = d3
        }
    }

    private long GetGraphDistance(Dictionary<long, HashSet<long>> graph, long start, long target)
    {
        var todos = new HashSet<(long node, long distance)> { (start, 0) };
        var visitedWithDistances = new Dictionary<long, long> { { start, 0 } };

        while (todos.Any())
        {
            var todo = todos.First();
            todos.Remove(todo);
            var neighbours = graph[todo.node];
            var newDistance = todo.distance + 1;

            foreach (var neighbour in neighbours)
            {
                if (!visitedWithDistances.ContainsKey(neighbour) || newDistance < visitedWithDistances[neighbour])
                {
                    todos.Add((neighbour, newDistance));
                    visitedWithDistances[neighbour] = newDistance;
                }
            }
        }

        return visitedWithDistances[target];
    }

    private void WriteMapToFile(Dictionary<(long x, long y), long> map, string filename)
    {
        var xs = map.Select(x => x.Key.x);
        var ys = map.Select(x => x.Key.y);
        var minX = xs.Min();
        var maxX = xs.Max();
        var minY = ys.Min();
        var maxY = ys.Max();
        var maxValue = map.Values.Max();
        var maxValueLength = maxValue.ToString().Length;

        var result = new StringBuilder();

        for (var y = minY; y <= maxY; y++)
        {
            for (var x = minX; x <= maxX; x++)
            {
                if (map.TryGetValue((x, y), out var value))
                {
                    result.Append(value.ToString().PadLeft(maxValueLength + 2));
                }
                else
                {
                    result.Append(string.Empty.PadLeft(maxValueLength + 2));
                }
            }

            result.AppendLine();
        }

        if (File.Exists(filename))
        {
            File.Delete(filename);
        }

        File.WriteAllText(filename, result.ToString());
    }

    private Dictionary<(long x, long y), long> Map(Dictionary<long, HashSet<long>> graph, Dictionary<long, (long x, long y)> lightPositions)
    {
        var startNode = graph.OrderByDescending(x => x.Value.Count).First().Key;
        var start = (x: 0L, y: 0L, node: startNode);

        var result = new Dictionary<(long x, long y), long> { { (start.x, start.y), start.node } };
        var resultNodes = new HashSet<long> { start.node };
        var minX = start.x;
        var maxX = start.x;
        var minY = start.y;
        var maxY = start.y;
        var todos = new List<(long x, long y, long node)> { start };

        while (todos.Any())
        {
            todos = todos.OrderByDescending(x => graph[x.node].Count).ToList();

            var todo = todos[0];
            todos.RemoveAt(0);
            var node = todo.node;
            var x = todo.x;
            var y = todo.y;
            var otherNodes = graph[node];

            while (otherNodes.Where(x => !resultNodes.Contains(x)).Any())
            {
                var otherNodesTodo = otherNodes.Where(x => !resultNodes.Contains(x)).ToList();
                var otherNode = otherNodesTodo.First();

                void Place(long node, (long x, long y) position)
                {
                    result.Add(position, node);
                    resultNodes.Add(node);
                    todos.Add((position.x, position.y, node));
                    otherNodesTodo.Remove(otherNode);
                    minX = Math.Min(minX, position.x);
                    maxX = Math.Max(maxX, position.x);
                    minY = Math.Min(minY, position.y);
                    maxY = Math.Max(maxY, position.y);
                }

                void TryPlace(long node, (long x, long y) position1, (long x, long y) position2)
                {
                    if ((result.TryGetValue(position1, out var nodeOnPosition1) && nodeOnPosition1 == node)
                        || (result.TryGetValue(position2, out var nodeOnPosition2) && nodeOnPosition2 == node))
                    {
                        // node is already positioned
                        return;
                    }

                    if (!result.TryGetValue(position1, out var _))
                    {
                        // use position1
                        Place(node, position1);
                    }

                    if (!result.TryGetValue(position2, out var _))
                    {
                        // use position2
                        Place(node, position2);
                    }

                    throw new InvalidOperationException($"node can't be positioned, neither in {position1} nor {position2}");
                }

                if (otherNodesTodo.Count() == 4)
                {
                    // nothing has been placed, yet, we can decide freely, so we pick left
                    Place(otherNode, (x - 1, y));
                }
                else
                {
                    var otherNodeNeighbours = graph[node];

                    var leftPosition = (x - 1, y);
                    var rightPosition = (x + 1, y);
                    var belowPosition = (x, y + 1);
                    var abovePosition = (x, y - 1);

                    var mustNotPlaceLeft = otherNodes.Count < 4 && x - 1 < minX;
                    var mustNotPlaceRight = otherNodes.Count < 4 && x + 1 > maxX;
                    var mustNotPlaceAbove = otherNodes.Count < 4 && y - 1 < minY;
                    var mustNotPlaceBelow = otherNodes.Count < 4 && y + 1 > maxY;

                    // get surrounding node with shared neighbour

                    if (result.TryGetValue(leftPosition, out var leftNeighbour) && graph[leftNeighbour].Intersect(otherNodeNeighbours).Any())
                    {
                        // left neighbour shares a node, so we need to place the otherNode above or below

                        if (mustNotPlaceAbove)
                        {
                            Place(otherNode, belowPosition);
                        }
                        else if (mustNotPlaceBelow)
                        {
                            Place(otherNode, abovePosition);
                        }
                        else
                        {
                            TryPlace(otherNode, abovePosition, belowPosition);
                        }
                    }
                    else if (result.TryGetValue(rightPosition, out var rightNeighbour) && graph[rightNeighbour].Intersect(otherNodeNeighbours).Any())
                    {
                        // right neighbour shares a node, so we need to place the otherNode above or below

                        if (mustNotPlaceAbove)
                        {
                            Place(otherNode, belowPosition);
                        }
                        else if (mustNotPlaceBelow)
                        {
                            Place(otherNode, abovePosition);
                        }
                        else
                        {
                            TryPlace(otherNode, abovePosition, belowPosition);
                        }
                    }
                    else if (result.TryGetValue(belowPosition, out var belowNeighbour) && graph[belowNeighbour].Intersect(otherNodeNeighbours).Any())
                    {
                        // below neighbour shares a node, so we need to place the otherNode left or right

                        if (mustNotPlaceLeft)
                        {
                            Place(otherNode, rightPosition);
                        }
                        else if (mustNotPlaceRight)
                        {
                            Place(otherNode, leftPosition);
                        }
                        else
                        {
                            TryPlace(otherNode, leftPosition, rightPosition);
                        }
                    }
                    else if (result.TryGetValue(abovePosition, out var aboveNeighbour) && graph[aboveNeighbour].Intersect(otherNodeNeighbours).Any())
                    {
                        // above neighbour shares a node, so we need to place the otherNode left or right

                        if (mustNotPlaceLeft)
                        {
                            Place(otherNode, rightPosition);
                        }
                        else if (mustNotPlaceRight)
                        {
                            Place(otherNode, leftPosition);
                        }
                        else
                        {
                            TryPlace(otherNode, leftPosition, rightPosition);
                        }
                    }
                    else
                    {
                        // no surrounding node with shared neighbour found, so we can still place freely whereever there is space

                        if (!mustNotPlaceLeft && !result.TryGetValue(leftPosition, out var _))
                        {
                            Place(otherNode, leftPosition);
                        }
                        else if (!mustNotPlaceRight && !result.TryGetValue(rightPosition, out var _))
                        {
                            Place(otherNode, rightPosition);
                        }
                        else if (!mustNotPlaceBelow && !result.TryGetValue(belowPosition, out var _))
                        {
                            Place(otherNode, belowPosition);
                        }
                        else if (!mustNotPlaceAbove && !result.TryGetValue(abovePosition, out var _))
                        {
                            Place(otherNode, abovePosition);
                        }
                        else
                        {
                            throw new InvalidOperationException($"no position found for node {otherNode}");
                        }
                    }
                }

                resultNodes.Add(node);
            }
        }

        return result;
    }

    private void PruneOuterNodes(Dictionary<long, HashSet<long>> graph)
    {
        var maxConnections = graph.Select(x => x.Value.Count).Max();
        var outerNodes = graph.Where(x => x.Value.Count < maxConnections).ToList();

        foreach (var outerNode in outerNodes)
        {
            graph.Remove(outerNode.Key);

            foreach (var otherNode in outerNode.Value)
            {
                graph[otherNode].Remove(outerNode.Key);
            }
        }
    }

    private List<KeyValuePair<long, HashSet<long>>> GetGraphInnerNodes(Dictionary<long, HashSet<long>> graph)
    {
        var maxConnections = graph.Select(x => x.Value.Count).Max();

        return graph
            .Where(x => x.Value.Count == maxConnections)
            .ToList();
    }

    private Dictionary<long, HashSet<long>> BuildGraph(IEnumerable<string> input)
    {
        var result = new Dictionary<long, HashSet<long>>();

        foreach (var line in input)
        {
            var splitterPosition = line.IndexOf('-');
            var currentNode = long.Parse(line.Substring(0, splitterPosition));
            var otherNodes = line.Substring(splitterPosition + 1).Split(',').Select(x => long.Parse(x));

            foreach (var otherNode in otherNodes)
            {
                this.AddToDictionary(result, currentNode, otherNode);
                this.AddToDictionary(result, otherNode, currentNode);
            }
        }

        return result;
    }

    private void AddToDictionary(Dictionary<long, HashSet<long>> dict, long currentNode, long otherNode)
    {
        HashSet<long> currentNodeResultEntry;

        if (!dict.TryGetValue(currentNode, out currentNodeResultEntry))
        {
            currentNodeResultEntry = new HashSet<long>();
            dict.Add(currentNode, currentNodeResultEntry);
        }

        currentNodeResultEntry.Add(otherNode);
    }
}
