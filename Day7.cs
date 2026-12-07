using System.Diagnostics.Contracts;
using System.Text.RegularExpressions;

public class Day7
{
    public void Run1()
    {
        {
            var demoData = DataHelper.GetLines("day7demo.txt");
            var demoLocations = this.Parse(demoData);
            var demoShovelLocation = this.FindLocation(demoLocations, "SHOVEL");
            Console.WriteLine($"demo SHOVEL is at {demoShovelLocation}");
        }

        {
            var data = DataHelper.GetLines("day7.txt");
            var locations = this.Parse(data);
            var shovelLocation = this.FindLocation(locations, "SHOVEL");
            Console.WriteLine($"SHOVEL is at {shovelLocation}");
        }
    }

    public void Run2()
    {
        var data = DataHelper.GetLines("day7.txt");
        var locations = this.Parse(data, addAdditionalRules: true);
        
        foreach (var location in locations)
        {
            foreach (var entry in location.Value)
            {
                Console.WriteLine(entry.Equations());
            }
        }

        // then just solve the equations with a solver and find (XX, XY) ... -.-
    }

    private (long x, long y) FindLocation(
        Dictionary<string, List<LocationDescription>> locations,
        string target)
    {
        // part 1: just ignore other entries for now, if there are multiple for this target
        var entry = locations[target].First();

        return entry.Type switch
        {
            LocationDescriptionType.IsAt => entry.Coordinates,
            LocationDescriptionType.IsRelativeTo => this.Add(this.FindLocation(locations, entry.OtherName), entry.Coordinates),
            LocationDescriptionType.IsBetween => this.Between(this.FindLocation(locations, entry.OtherName), this.FindLocation(locations, entry.OtherName2)),
            _ => throw new InvalidOperationException($"Type {entry.Type} is unknown"),
        };
    }
    private (long x, long y) Add((long x, long y) a, (long x, long y) b)
        => (a.x + b.x, a.y + b.y);

    private (long x, long y) Between((long x, long y) a, (long x, long y) b)
        => ((a.x + b.x) / 2, (a.y + b.y) / 2);

    private Dictionary<string, List<LocationDescription>> Parse(string[] lines, bool addAdditionalRules = false)
    {
        var result = new Dictionary<string, List<LocationDescription>>();
        var isAtRegex = "([A-Z]+) is at ([0-9]+),([0-9]+)";
        var isRelativeToRegex = "([A-Z]+) is ([\\+-][0-9]+),([\\+-][0-9]+) from ([A-Z]+)";
        var isBetweenRegex = "([A-Z]+) is between ([A-Z]+) and ([A-Z]+)";

        void AddResultItem(LocationDescription item)
        {
            if (!result.ContainsKey(item.Name))
            {
                result[item.Name] = [];
            }

            result[item.Name].Add(item);
        }

        foreach (var line in lines)
        {
            var isAtMatch = Regex.Match(line, isAtRegex);
            var isRelativeToMatch = Regex.Match(line, isRelativeToRegex);
            var isBetweenMatch = Regex.Match(line, isBetweenRegex);

            if (isAtMatch.Success)
            {
                var resultItem = new LocationDescription
                {
                    Name = isAtMatch.Groups[1].Value,
                    Type = LocationDescriptionType.IsAt,
                    Coordinates = (long.Parse(isAtMatch.Groups[2].Value), long.Parse(isAtMatch.Groups[3].Value)),
                };

                AddResultItem(resultItem);

                continue;
            }
            else if (isRelativeToMatch.Success)
            {
                var resultItem = new LocationDescription
                {
                    Name = isRelativeToMatch.Groups[1].Value,
                    Type = LocationDescriptionType.IsRelativeTo,
                    Coordinates = (long.Parse(isRelativeToMatch.Groups[2].Value), long.Parse(isRelativeToMatch.Groups[3].Value)),
                    OtherName = isRelativeToMatch.Groups[4].Value,
                };

                AddResultItem(resultItem);

                continue;
            }
            else if (isBetweenMatch.Success)
            {
                var resultItem = new LocationDescription
                {
                    Name = isBetweenMatch.Groups[1].Value,
                    Type = LocationDescriptionType.IsBetween,
                    OtherName = isBetweenMatch.Groups[2].Value,
                    OtherName2 = isBetweenMatch.Groups[3].Value,
                };

                AddResultItem(resultItem);

                continue;
            }
            else
            {
                throw new InvalidOperationException($"Invalid input line: {line}");
            }
        }

        return result;
    }

    private class LocationDescription
    {
        public string Name { get; set; }

        public LocationDescriptionType Type { get; set; }

        public (long x, long y) Coordinates { get; set; }

        public string OtherName { get; set; }

        public string OtherName2 { get; set; }

        public override string ToString()
        {
            return this.Type switch
            {
                LocationDescriptionType.IsAt => $"{this.Name} is at {this.Coordinates}",
                LocationDescriptionType.IsRelativeTo => $"{this.Name} is {this.Coordinates} from {this.OtherName}",
                LocationDescriptionType.IsBetween => $"{this.Name} is between {this.OtherName} and {this.OtherName2}",
                _ => throw new InvalidOperationException($"Type {this.Type} is unknown"),
            };
        }

        public string Equations()
        {
            return this.Type switch
            {
                LocationDescriptionType.IsAt => $"{this.Name}X = {this.Coordinates.x}\n{this.Name}Y = {this.Coordinates.y}",
                LocationDescriptionType.IsRelativeTo => $"{this.Name}X = {this.OtherName}X + {this.Coordinates.x}\n{this.Name}Y = {this.OtherName}Y + {this.Coordinates.y}",
                LocationDescriptionType.IsBetween => $"{this.Name}X = ({this.OtherName}X + {this.OtherName2}X) / 2\n{this.Name}Y = ({this.OtherName}Y + {this.OtherName2}Y) / 2",
                _ => throw new InvalidOperationException($"Type {this.Type} is unknown"),
            };
        }
    }

    private enum LocationDescriptionType
    {
        IsAt,
        IsRelativeTo,
        IsBetween,
    }
}
