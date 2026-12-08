using System.Text;

public class Day8
{
    private const string demoInput = "Seed: abcde\nPassword start: 60\nPassword length: 8";

    public void Run1()
    {
        var demoLines = demoInput.Split('\n');
        var demoPassword = this.GetPassword(demoLines, Mode.Part1);
        Console.WriteLine("Demo password is " + demoPassword);

        var inputLines = DataHelper.GetLines("day8.txt");
        var password = this.GetPassword(inputLines, Mode.Part1);
        Console.WriteLine("password is " + password);
    }

    public void Run2()
    {
        var demoLines = demoInput.Split('\n');
        var demoPassword = this.GetPassword(demoLines, Mode.Part2);
        Console.WriteLine("Demo password is " + demoPassword);

        var inputLines = DataHelper.GetLines("day8.txt");
        var password = this.GetPassword(inputLines, Mode.Part2);
        Console.WriteLine("password is " + password);
    }

    private string GetPassword(string[] lines, Mode mode)
    {
        var seed = lines[0].Substring("Seed: ".Length);
        var seedLength = seed.Length;
        var passwordStart = long.Parse(lines[1].Substring("Password start: ".Length));
        var passwordLength = int.Parse(lines[2].Substring("Password length: ".Length));

        if (mode == Mode.Part2)
        {
            passwordStart += 100000000000000L;
        }

        var result = new StringBuilder();

        for (var i = passwordStart - 1; i < passwordStart - 1 + passwordLength; i++)
        {
            result.Append(this.FindChar(i, seed, seedLength));
        }

        return result.ToString();
    }

    private char FindChar(long targetIndex, string seed, int seedLength)
    {
        if (targetIndex < seedLength)
        {
            return seed[(int)targetIndex];
        }

        long lastIndex = seedLength;        
        long step = 1;
        
        while (lastIndex < targetIndex)
        {
            step++;
            lastIndex += step;
        }

        var indexInStep = targetIndex - lastIndex + step - 1;

        return this.FindChar(2 * step - indexInStep - 2, seed, seedLength);
    }

    private enum Mode
    {
        Part1,
        Part2,
    }
}
