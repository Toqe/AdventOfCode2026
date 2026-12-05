public class Day1
{
    public void Run1()
    {
        //var data = DataHelper.GetLines("day1demo.txt");
        var data = DataHelper.GetLines("day1.txt");

        var mostCommonNumbers = data
            .Select(x => long.Parse(x))
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Select(x => x.Key)
            .Take(3)
            .ToList();

        var result = mostCommonNumbers[0] * mostCommonNumbers[1] * mostCommonNumbers[2];
        Console.WriteLine(result);
    }

    public void Run2()
    {
        //var data = DataHelper.GetLines("day1demo.txt");
        var data = DataHelper.GetLines("day1.txt");

        var leastCommonNumbers = data
            .Select(x => long.Parse(x))
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Select(x => x.Key)
            .Take(3)
            .ToList();

        var result = leastCommonNumbers[0] * leastCommonNumbers[1] * leastCommonNumbers[2];
        Console.WriteLine(result);
    }
}
