public class Day4
{
    public void Run1()
    {
        Console.WriteLine(GetMinInstructions("rgbrgbrgbr") + " == 3");
        Console.WriteLine(GetMinInstructions("?rv") + " == 2");
        Console.WriteLine(GetMinInstructions("o??v???y") + " == 5");
        Console.WriteLine(GetMinInstructions("??bg?v??") + " == 4");
        Console.WriteLine(GetMinInstructions("??b?????") + " == 1");
        Console.WriteLine(GetMinInstructions("???") + " == 1");

        var input = DataHelper.GetLines("day4.txt");
        var result = 0L;

        foreach (var line in input)
        {
            result += this.GetMinInstructions(line);
        }

        Console.WriteLine("result = " + result);
    }

    public void Run2()
    {
        var demoBarcode = @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r".Replace(Environment.NewLine, string.Empty);

        Console.WriteLine(GetMinInstructions(demoBarcode) + " == 16");

        var input = string.Join(string.Empty, DataHelper.GetLines("day4.txt"));
        var result = GetMinInstructions(input);
        Console.WriteLine("result = " + result);
    }

    private int GetMinInstructions(string input)
    {
        if (string.IsNullOrWhiteSpace(input.Replace("?", "").Trim()))
        {
            return 1;
        }

        for (var i = 1; i < input.Length; i++)
        {
            var array = new char[i];

            for (var x = 0; x < array.Length; x++)
            {
                array[x] = input[x];
            }

            var impossible = false;

            for (var x = i; x < input.Length; x++)
            {
                var posInArray = x % i;

                if (array[posInArray] == '?')
                {
                    array[posInArray] = input[x];
                    continue;
                }

                if (input[x] != '?' && array[posInArray] != input[x])
                {
                    impossible = true;
                    break;
                }
            }

            if (!impossible)
            {
                return i;
            }
        }

        return input.Length;
    }
}
