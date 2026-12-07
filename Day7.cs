using System.Diagnostics.Contracts;
using System.Text.RegularExpressions;

public class Day7
{
    private readonly Random random = new();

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
        {
            var data = DataHelper.GetLines("day7.txt");
            var locations = this.Parse(data, addAdditionalRules: true);
            var xLocation = this.FindLocationPart2(locations, "X", [], []);
            Console.WriteLine($"X is at {xLocation}");
        }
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

    private (long x, long y)? FindLocationPart2(
        Dictionary<string, List<LocationDescription>> locations,
        string target,
        HashSet<Guid> alreadyVisited,
        Dictionary<string, (long x, long y)?> cache)
    {
        if (cache.ContainsKey(target))
        {
            return cache[target];
        }

        Console.WriteLine($"looking for {target}");

        if (!locations.ContainsKey(target))
        {
            return null;
        }

        foreach (var entry in locations[target].OrderBy(x => random.Next()))
        {
            if (alreadyVisited.Contains(entry.Id))
            {
                continue;
            }

            Console.WriteLine($"evaluating {entry}");

            var newAlreadyVisited = new HashSet<Guid>(alreadyVisited.Append(entry.Id));

            switch (entry.Type)
            {
                case LocationDescriptionType.IsAt:
                {
                    cache[entry.Name] = entry.Coordinates;
                    return entry.Coordinates;
                }

                case LocationDescriptionType.IsRelativeTo:
                {
                    var otherLocation = this.FindLocationPart2(locations, entry.OtherName, newAlreadyVisited, cache);

                    if (otherLocation == null)
                    {
                        continue;
                    } 
                    
                    var result = this.Add(otherLocation.Value, entry.Coordinates);
                    cache[entry.Name] = result;
                    return result;
                }

                case LocationDescriptionType.IsBetween:
                {
                    var otherLocation1 = this.FindLocationPart2(locations, entry.OtherName, newAlreadyVisited, cache);
                    var otherLocation2 = this.FindLocationPart2(locations, entry.OtherName2, newAlreadyVisited, cache);

                    if (otherLocation1 == null || otherLocation2 == null)
                    {
                        continue;
                    }

                    var result = this.Between(otherLocation1.Value, otherLocation2.Value);
                    cache[entry.Name] = result;
                    return result;
                }

                case LocationDescriptionType.IsDoubleWay:
                {
                    var otherLocation1 = this.FindLocationPart2(locations, entry.OtherName, newAlreadyVisited, cache);

                    if (otherLocation1 == null)
                    {
                        continue;
                    }

                    var otherLocation2 = this.FindLocationPart2(locations, entry.OtherName2, newAlreadyVisited, cache);

                    if (otherLocation2 == null)
                    {
                        continue;
                    }

                    var result = this.Double(otherLocation1.Value, otherLocation2.Value);
                    cache[entry.Name] = result;
                    return result;
                }

                default:
                    throw new InvalidOperationException($"Type {entry.Type} is unknown");
            }
        }

        return null;
    }

    private (long x, long y) Add((long x, long y) a, (long x, long y) b)
        => (a.x + b.x, a.y + b.y);

    private (long x, long y) Between((long x, long y) a, (long x, long y) b)
        => ((a.x + b.x) / 2, (a.y + b.y) / 2);

    private (long x, long y) Double((long x, long y) a, (long x, long y) b)
        => (2 * b.x - a.x, 2 * b.y - a.y);

    private (long x, long y) Negate((long x, long y) a)
        => (-a.x, -a.y);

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

                if (addAdditionalRules)
                {
                    resultItem = new LocationDescription
                    {
                        Name = isRelativeToMatch.Groups[4].Value,
                        Type = LocationDescriptionType.IsRelativeTo,
                        Coordinates = this.Negate((long.Parse(isRelativeToMatch.Groups[2].Value), long.Parse(isRelativeToMatch.Groups[3].Value))),
                        OtherName = isRelativeToMatch.Groups[1].Value,
                    };

                    AddResultItem(resultItem);
                }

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

                if (addAdditionalRules)
                {
                    resultItem = new LocationDescription
                    {
                        Name = isBetweenMatch.Groups[3].Value,
                        Type = LocationDescriptionType.IsDoubleWay,
                        OtherName = isBetweenMatch.Groups[2].Value,
                        OtherName2 = isBetweenMatch.Groups[1].Value,
                    };

                    AddResultItem(resultItem);

                    resultItem = new LocationDescription
                    {
                        Name = isBetweenMatch.Groups[2].Value,
                        Type = LocationDescriptionType.IsDoubleWay,
                        OtherName = isBetweenMatch.Groups[3].Value,
                        OtherName2 = isBetweenMatch.Groups[1].Value,
                    };

                    AddResultItem(resultItem);
                }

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
        public Guid Id { get; } = Guid.NewGuid();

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
                LocationDescriptionType.IsDoubleWay => $"{this.Name} is double the way from {this.OtherName} to {this.OtherName2}",
                _ => throw new InvalidOperationException($"Type {this.Type} is unknown"),
            };
        }
    }

    private enum LocationDescriptionType
    {
        IsAt,
        IsRelativeTo,
        IsBetween,
        IsDoubleWay,
    }
}
