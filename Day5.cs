public class Day5
{
    public void Run1()
    {
        // what is the sum of every number reachable in at most three button presses?

        {
            var demoInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";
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

    }

    private HashSet<long> GetDistinctNumbers(List<Func<long, long>> buttonActions)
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
                    distinctNumbers.Add(valueAfterAction);

                    if (todo.buttonPressesLeft > 1)
                    {
                        var newTodo = (valueAfterAction, todo.buttonPressesLeft - 1);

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
}
