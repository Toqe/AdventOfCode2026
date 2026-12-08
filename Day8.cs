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

    // idea: define a xseed infinitely long string, l = length of seed
    //   step 0: xseed[0..l-1] = seed
    //   step 1: xseed[l] = xseed[0]
    //   step 2: xseed[l+1..l+2] = xseed[2..1]
    //   step 3: xseed[l+3..l+5] = xseed[4..2]
    //   step 4: xseed[l+6..l+9] = xseed[6..3]
    //   step 5: xseed[l+10..l+14] = xseed[8..4]
    // so you< can determine, in which step targetIndex lies and which index it is in there and then track back
    // to a previous index. if you do that long enough you'll end up in the seed.
    // this algorithm can be improved by calculating the step using gauss summation formula sum(1..n) = n(n+1)/2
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
