using System.Globalization;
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
            var demoProjection = this.GetProjection(demoGraph, [1, 2, 3, 4, 5, 6, 7, 8, 9]);
            // this.PrintProjection(demoProjection, "/tmp/day6-demo.txt");
            var demoResult = this.FixProjection(demoProjection, demoLightPositions, 7);
            Console.WriteLine($"7 is at {demoResult}");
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
            var projection = this.GetProjection(graph, [1, 2, 3, 2026]);
            var result = this.FixProjection(projection, lightPositions, 2026);
            Console.WriteLine($"2026 is at {result}");
        }
    }

    private (long x, long y) FixProjection(
        List<(long node, long x, long y)> projection,
        Dictionary<long, (long x, long y)> lightPositions,
        long targetNode)
    {
        var firstLightPosition = lightPositions.First();
        var otherLightPositions = lightPositions.Skip(1).ToList();
        var firstLightPositionInOriginalProjection = projection.First(x => x.node == firstLightPosition.Key);
        var deltaX = firstLightPosition.Value.x - firstLightPositionInOriginalProjection.x;
        var deltaY = firstLightPosition.Value.y - firstLightPositionInOriginalProjection.y;
        var flipOptions = new List<bool> { false, true };
        var rotateOptions = new List<int> { 0, 90, 180, 270 };

        foreach (var flipX in flipOptions)
        {
            foreach (var flipY in flipOptions)
            {
                foreach (var rotationDegrees in rotateOptions)
                {
                    var matchesAllOtherLights = true;

                    foreach (var otherLightPosition in lightPositions)
                    {
                        var otherLightPositionInOriginalProjection = projection.First(x => x.node == otherLightPosition.Key);

                        var (x, y) = this.Transform(
                            otherLightPositionInOriginalProjection.x,
                            otherLightPositionInOriginalProjection.y,
                            deltaX,
                            deltaY,
                            flipX,
                            flipY,
                            rotationDegrees,
                            firstLightPosition.Value);


                        if (otherLightPosition.Value.x != x || otherLightPosition.Value.y != y)
                        {
                            if (otherLightPosition.Key == firstLightPosition.Key)
                            {
                                throw new InvalidOperationException();
                            }

                            matchesAllOtherLights = false;
                            break;
                        }
                    }

                    if (matchesAllOtherLights)
                    {
                        var targetNodeProject = projection.First(x => x.node == targetNode);

                        return this.Transform(
                            targetNodeProject.x, 
                            targetNodeProject.y,
                            deltaX,
                            deltaY,
                            flipX,
                            flipY,
                            rotationDegrees,
                            firstLightPosition.Value);
                    }
                }
            }
        }

        throw new InvalidOperationException();
    }

    private (long x, long y) Transform(
        long x,
        long y,
        long deltaX,
        long deltaY,
        bool flipX,
        bool flipY,
        int rotationDegrees,
        (long x, long y) firstLightPosition)
    {
        x = x + deltaX;
        y = y + deltaY;

        if (flipX)
        {
            var fx = x - firstLightPosition.x;
            x = firstLightPosition.x - fx;
        }

        if (flipY)
        {
            var fy = y - firstLightPosition.y;
            y = firstLightPosition.y - fy;
        }

        // rotate by rotationDegrees around firstLightPosition
        var dx = x - firstLightPosition.x;
        var dy = y - firstLightPosition.y;

        (x, y) = rotationDegrees switch
        {
            0 => (x, y),
            90 => (firstLightPosition.x - dy, firstLightPosition.y + dx),
            180 => (firstLightPosition.x - dx, firstLightPosition.y - dy),
            270 => (firstLightPosition.x + dy, firstLightPosition.y - dx),
            _ => throw new InvalidOperationException($"unsupported rotation {rotationDegrees}"),
        };

        return (x, y);
    }

    private void PrintProjection(List<(long node, long x, long y)> projection, string filename)
    {
        var xs = projection.Select(x => x.x);
        var ys = projection.Select(x => x.y);
        var minX = xs.Min();
        var maxX = xs.Max();
        var minY = ys.Min();
        var maxY = ys.Max();
        var maxNode = projection.Select(x => x.node).Max();
        var maxNodeLength = maxNode.ToString(CultureInfo.InvariantCulture).Length;
        var result = new StringBuilder();

        for (var y = minY; y <= maxY; y++)
        {
            for (var x = minX; x <= maxX; x++)
            {
                var node = projection.First(z => z.x == x && z.y == y).node;
                result.Append(node.ToString(CultureInfo.InvariantCulture).PadLeft(maxNodeLength + 1));
            }

            result.AppendLine();
        }

        if (File.Exists(filename))
        {
            File.Delete(filename);
        }

        File.WriteAllText(filename, result.ToString());
    }

    private List<(long node, long x, long y)> GetProjection(
        Dictionary<long, HashSet<long>> graph,
        List<long> relevantNodes)
    {
        // Map out starting with a randomly picked corner n1 and placing n1 as (0,0) on the grid.
        // Then find the other corners n2 and n3 and put them also on the grid.
        // n1------n2
        // |
        // |
        // |
        // n3

        var corners = graph.Where(x => x.Value.Count == 2).ToList();
        var n1 = corners[0];
        var n1EdgeDistances = this.GetGraphDistances(graph, n1.Key, 3);

        var otherCorners = corners.OrderBy(x => n1EdgeDistances[x.Key]).ToList();
        var n2 = otherCorners[1];
        var n3 = otherCorners[2];

        // lay out the edge nodes

        var n2EdgeDistances = this.GetGraphDistances(graph, n2.Key, 3);
        var n3EdgeDistances = this.GetGraphDistances(graph, n3.Key, 3);

        // the border of an n x n grid has 4 * (n - 1) nodes
        var sideLength = n1EdgeDistances.Count / 4 + 1;
        var xEdgeNodes = new long[sideLength];
        var yEdgeNodes = new long[sideLength];
        xEdgeNodes[0] = n1.Key;
        xEdgeNodes[xEdgeNodes.Length - 1] = n2.Key;
        yEdgeNodes[0] = n1.Key;
        yEdgeNodes[yEdgeNodes.Length - 1] = n3.Key;

        for (var i = 1; i < Math.Max(xEdgeNodes.Length - 1, yEdgeNodes.Length - 1); i++)
        {
            var nodes = n1EdgeDistances.Where(x => x.Value == i);

            foreach (var node in nodes)
            {
                var n2Distance = n2EdgeDistances[node.Key];
                var n3Distance = n3EdgeDistances[node.Key];

                if (n2Distance < n3Distance)
                {
                    xEdgeNodes[i] = node.Key;
                }
                else
                {
                    yEdgeNodes[i] = node.Key;
                }
            }
        }

        // for (var x = 0; x < xEdgeNodes.Length; x++)
        // {
        //     Console.Write(xEdgeNodes[x] + " ");
        // }

        // Console.WriteLine();

        // for (var y = 1; y < yEdgeNodes.Length; y++)
        // {
        //     Console.WriteLine(yEdgeNodes[y]);
        // }

        // find the coordinates for the relevant points

        var xDistances = new List<(long node, long x, long distance)>();

        for (var x = 0; x < xEdgeNodes.Length; x++)
        {
            var distances = this.GetGraphDistances(graph, xEdgeNodes[x], 4);
            
            foreach (var relevantNode in relevantNodes)
            {
                var distance = distances[relevantNode];
                xDistances.Add((relevantNode, x, distance));
            }
        }

        var yDistances = new List<(long node, long y, long distance)>();

        for (var y = 0; y < yEdgeNodes.Length; y++)
        {
            var distances = this.GetGraphDistances(graph, yEdgeNodes[y], 4);
            
            foreach (var relevantNode in relevantNodes)
            {
                var distance = distances[relevantNode];
                yDistances.Add((relevantNode, y, distance));
            }
        }

        var result = new List<(long node, long x, long y)>();

        foreach (var relevantNode in relevantNodes)
        {
            var x = xDistances
                .Where(x => x.node == relevantNode)
                .OrderBy(x => x.distance)
                .First().x;

            var y = yDistances
                .Where(x => x.node == relevantNode)
                .OrderBy(x => x.distance)
                .First().y;

            result.Add((relevantNode, x, y));
        }

        return result;
    }

    private Dictionary<long, long> GetGraphDistances(Dictionary<long, HashSet<long>> graph, long start, int maxNeighboursFilter)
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
                if (graph[neighbour].Count > maxNeighboursFilter)
                {
                    continue;
                }

                if (!visitedWithDistances.ContainsKey(neighbour) || newDistance < visitedWithDistances[neighbour])
                {
                    todos.Add((neighbour, newDistance));
                    visitedWithDistances[neighbour] = newDistance;
                }
            }
        }

        return visitedWithDistances;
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
