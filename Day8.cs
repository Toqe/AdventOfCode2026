using System.Text;

public class Day8
{
    public void Run1()
    {
        string demoInput = "Seed: abcde\nPassword start: 60\nPassword length: 8";
        var demoLines = demoInput.Split('\n');
        var demoPassword = this.GetPassword(demoLines);
        Console.WriteLine("Demo password is " + demoPassword);

        var inputLines = DataHelper.GetLines("day8.txt");
        var password = this.GetPassword(inputLines);
        Console.WriteLine("password is " + password);
    }

    public void Run2()
    {
        
    }

    private string GetPassword(string[] lines)
    {
        var seed = lines[0].Substring("Seed: ".Length);
        var passwordStart = int.Parse(lines[1].Substring("Password start: ".Length));
        var passwordLength = int.Parse(lines[2].Substring("Password length: ".Length));

        var extendedSeed = new StringBuilder(seed);
        var step = 1;

        while (extendedSeed.Length <= passwordStart + passwordLength)
        {
            Console.WriteLine(step + " " + extendedSeed.ToString());
            extendedSeed.Append(new string(extendedSeed.ToString().Substring(step - 1, step).Reverse().ToArray()));
            step++;
        }

        Console.WriteLine(step + " " + extendedSeed.ToString());

        return extendedSeed.ToString().Substring(passwordStart - 1, passwordLength);
    }
}
