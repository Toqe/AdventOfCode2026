public class Day5
{
    private const string demoInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    public void Run1()
    {
        // what is the sum of every number reachable in at most three button presses?

        {
            var demoButtonActions = this.GetButtonActions(demoInput).ToList();
            var demoDistinctNumbers = this.GetDistinctNumbers(demoButtonActions);
            var demoResult = demoDistinctNumbers.Sum();
            Console.WriteLine("demo result = " + demoResult);
        }

        {
            var input = DataHelper.GetLines("day5.txt").First();
            var buttonActions = this.GetButtonActions(input).ToList();
            var distinctNumbers = this.GetDistinctNumbers(buttonActions);
            var result = distinctNumbers.Sum();
            Console.WriteLine("result = " + result);
        }
    }

    public void Run2()
    {
        // What is the sum of every number reachable in any number of button presses (numbers with at most four digits)?
        {
            var demoButtonActions = this.GetButtonActions(demoInput).ToList();
            var demoDistinctNumbers = this.GetDistinctNumbers(demoButtonActions, Mode.Part2);
            var demoResult = demoDistinctNumbers.Sum();
            Console.WriteLine("demo result = " + demoResult);
        }

        {
            var input = DataHelper.GetLines("day5.txt").First();
            var buttonActions = this.GetButtonActions(input).ToList();
            var distinctNumbers = this.GetDistinctNumbers(buttonActions, Mode.Part2);
            var result = distinctNumbers.Sum();
            Console.WriteLine("result = " + result);
        }
    }

    private HashSet<long> GetDistinctNumbers(List<Func<long, long>> buttonActions, Mode mode = Mode.Part1)
    {
        var todos = new HashSet<(long number, int buttonPressesLeft)> { (0, 3) };
        var done = new HashSet<(long number, int buttonPressesLeft)>();
        var distinctNumbers = new HashSet<long> { 0 };

        while (todos.Any())
        {
            var todo = todos.First();
            todos.Remove(todo);

            if (todo.buttonPressesLeft > 0)
            {
                foreach (var buttonAction in buttonActions)
                {
                    var valueAfterAction = buttonAction(todo.number);

                    if (mode == Mode.Part2 && valueAfterAction >= 10000)
                    {
                        continue;
                    }

                    distinctNumbers.Add(valueAfterAction);

                    if (todo.buttonPressesLeft > 1)
                    {
                        var newButtonPressesLeft = mode == Mode.Part1
                            ? todo.buttonPressesLeft - 1
                            : todo.buttonPressesLeft;

                        var newTodo = (valueAfterAction, newButtonPressesLeft);

                        if (!(done.Contains(newTodo) || todos.Contains(newTodo)))
                        {
                            todos.Add(newTodo);
                        }
                    }
                }
            }

            done.Add(todo);
        }

        return distinctNumbers;
    }

    private IEnumerable<Func<long, long>> GetButtonActions(string input)
    {
        var buttons = input.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var button in buttons)
        {
            if (button == "[oct]")
            {
                yield return x => long.Parse(Convert.ToString(x, 8));
                continue;
            }

            if (button == "[bksp]")
            {
                yield return x =>
                {
                    if (x < 10)
                    {
                        return 0;
                    }

                    return x / 10;
                };

                continue;
            }

            if (button.StartsWith("[*"))
            {
                var value = long.Parse(button.Substring(2).TrimEnd(']'));
                yield return x => x * value;
                continue;
            }

            if (button.StartsWith("[/"))
            {
                var value = long.Parse(button.Substring(2).TrimEnd(']'));
                yield return x => x / value;
                continue;
            }

            var arrowIndex = button.IndexOf("->");

            if (arrowIndex >= 0)
            {
                var valueA = long.Parse(button.Substring(1, arrowIndex - 1));
                var valueB = long.Parse(button.Substring(arrowIndex + 2).TrimEnd(']'));
                yield return x => long.Parse(x.ToString().Replace(valueA.ToString(), valueB.ToString()));
                continue;
            }

            if (button.StartsWith("["))
            {
                var value = long.Parse(button.Substring(1).TrimEnd(']'));
                yield return x => x * 10 + value;
                continue;
            }

            throw new InvalidOperationException($"unknown button: {button}");
        }
    }

    private enum Mode
    {
        Part1 = 1,
        Part2 = 2,
    }
}
