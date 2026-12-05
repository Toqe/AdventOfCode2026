public class Day2
{
    private const string waypoints = "roygbv";

    public void Run1()
    {
        Console.WriteLine(GetTravelDistance("obbvb", waypoints, 0) + " == " + 16);
        Console.WriteLine(GetTravelDistance("roygbv", waypoints, 0) + " == " + 11);
        Console.WriteLine(GetTravelDistance("vbgyor", waypoints, 0) + " == " + 30);
        Console.WriteLine(GetTravelDistance("vvvvvv", waypoints, 0) + " == " + 35);

        var data = DataHelper.GetLines("day2.txt").First();
        Console.WriteLine("result: " + GetTravelDistance(data, waypoints, 0));
    }

    public void Run2()
    {
        Console.WriteLine(GetTravelDistance(OptimizeProgram("vrvbvg"), waypoints, 0) + " == " + 33);
        Console.WriteLine(GetTravelDistance(OptimizeProgram("groovyyoyo"), waypoints, 0) + " == " + 55);
        Console.WriteLine(GetTravelDistance(OptimizeProgram("roygbvroygbvroygbv"), waypoints, 0) + " == " + 103);

        var data = DataHelper.GetLines("day2.txt").First();
        Console.WriteLine("result: " + GetTravelDistance(OptimizeProgram(data), waypoints, 0));
    }

    private string OptimizeProgram(string program)
    {
        return new string(
            program.Where(x => x == 'r')
            .Concat(program.Where(x => x == 'v'))
            .Concat(program.Where(x => x == 'b'))
            .Concat(program.Where(x => x == 'g'))
            .Concat(program.Where(x => x == 'y'))
            .Concat(program.Where(x => x == 'o'))
            .ToArray());
    }

    private long GetTravelDistance(string program, string waypoints, int position)
    {
        if (program.Length == 0)
        {
            return 0;
        }

        var index = waypoints.IndexOf(program[0]);
        var distance = position >= index ? waypoints.Length + index - position : index - position;

        return distance + this.GetTravelDistance(program.Substring(1), waypoints, index);
    }
}
