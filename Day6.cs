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
    }

    private void PruneOuterNodes(Dictionary<long, HashSet<long>> dict)
    {
        var maxConnections = dict.Select(x => x.Value.Count).Max();
        var outerNodes = dict.Where(x => x.Value.Count < maxConnections).ToList();

        foreach (var outerNode in outerNodes)
        {
            dict.Remove(outerNode.Key);
            
            foreach (var otherNode in outerNode.Value)
            {
                dict[otherNode].Remove(outerNode.Key);
            }
        }
    }

    private List<KeyValuePair<long, HashSet<long>>> GetGraphInnerNodes(Dictionary<long, HashSet<long>> dict)
    {
        var maxConnections = dict.Select(x => x.Value.Count).Max();

        return dict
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
