public class Day12
{
    public void Run1()
    {
        var recursionLevel = 8;

        var demoInput = DataHelper.GetLines("day12demo.txt");
        var demoRooms = this.Parse(demoInput);
        var demoResult = this.GetMinimumDistance(demoRooms['T'], demoRooms, recursionLevel);
        Console.WriteLine("demo result = " + demoResult);

        var input = DataHelper.GetLines("day12.txt");
        var rooms = this.Parse(input);
        var result = this.GetMinimumDistance(rooms['T'], rooms, recursionLevel);
        Console.WriteLine("result = " + result);
    }

    public void Run2()
    {
        // done :D
    }

    private long GetMinimumDistance(Room room, Dictionary<char, Room> rooms, int recursionLevel)
    {
        var result = this.GetDistances(room, rooms, recursionLevel);
        var maxXY = room.Recursive.Length - 1;

        var resultItem = result
            .Where(kv => kv.Key.X == 0 && kv.Key.Position == Position.Left)
            .SelectMany(x => x.Value)
            .Where(v => v.X == maxXY && v.Position == Position.Right)
            .OrderBy(v => v.Distance)
            .FirstOrDefault();

        return resultItem.Distance;
    }

    private readonly Dictionary<(Room room, int level), Dictionary<StartPosition, List<TargetPosition>>> cache = [];

    private
        Dictionary<StartPosition, List<TargetPosition>>
        GetDistances(
            Room room,
            Dictionary<char, Room> rooms,
            int recursionLevel)
    {
        if (this.cache.TryGetValue((room, recursionLevel), out var cached))
        {
            return cached;
        }

        Dictionary<StartPosition, List<TargetPosition>> result = [];
        var maxXY = room.Recursive.Length - 1;

        void Explore(int startX, int startY, Position startPosition)
        {
            var done = new HashSet<(int x, int y, Position position)>();
            var todos = new PriorityQueue<(int x, int y, Position position, long distance), long>();
            todos.Enqueue((startX, startY, startPosition, 0), 0);

            while (todos.Count > 0)
            {
                var todo = todos.Dequeue();

                if (!done.Add((todo.x, todo.y, todo.position)))
                {
                    continue;
                }

                var innerRoomName = room.Recursive[todo.y][todo.x];
                var innerRoom = rooms[innerRoomName];

                KeyValuePair<StartPosition, List<TargetPosition>>? GetStartPosition()
                {
                    var innerResult = recursionLevel == 0
                        ? innerRoom.MundaneDistances
                        : this.GetDistances(innerRoom, rooms, recursionLevel - 1);

                    switch (todo.position)
                    {
                        case Position.Left:
                            if (innerResult.Keys.Any(k => k.X == 0 && k.Position == todo.position))
                            {
                                return innerResult.First(k => k.Key.X == 0 && k.Key.Position == todo.position);
                            }

                            break;

                        case Position.Right:
                            if (innerResult.Keys.Any(k => k.X == maxXY && k.Position == todo.position))
                            {
                                return innerResult.First(k => k.Key.X == maxXY && k.Key.Position == todo.position);
                            }

                            break;

                        case Position.Up:
                            if (innerResult.Keys.Any(k => k.Y == 0 && k.Position == todo.position))
                            {
                                return innerResult.First(k => k.Key.Y == 0 && k.Key.Position == todo.position);
                            }

                            break;

                        case Position.Down:
                            if (innerResult.Keys.Any(k => k.Y == maxXY && k.Position == todo.position))
                            {
                                return innerResult.First(k => k.Key.Y == maxXY && k.Key.Position == todo.position);
                            }

                            break;
                    }

                    return null;
                }

                var innerStartPosition = GetStartPosition();

                if (innerStartPosition != null)
                {
                    foreach (var innerTargetPosition in innerStartPosition.Value.Value)
                    {
                        var nextPosition = innerTargetPosition.X == 0 ? Position.Right
                            : innerTargetPosition.X == maxXY ? Position.Left
                            : innerTargetPosition.Y == 0 ? Position.Down
                            : Position.Up;

                        (int x, int y) nextOuterXY = nextPosition == Position.Left ? (todo.x + 1, todo.y)
                            : nextPosition == Position.Right ? (todo.x - 1, todo.y)
                            : nextPosition == Position.Down ? (todo.x, todo.y - 1)
                            : (todo.x, todo.y + 1);

                        var nextDistance = todo.distance + innerTargetPosition.Distance + 1;

                        if (nextOuterXY.x < 0 || nextOuterXY.y < 0 || nextOuterXY.x > maxXY || nextOuterXY.y > maxXY)
                        {
                            var resultKey = new StartPosition(startX, startY, startPosition);
                            result.TryAdd(resultKey, []);

                            var finishPosition = nextPosition == Position.Left ? Position.Right
                                : nextPosition == Position.Right ? Position.Left
                                : nextPosition == Position.Up ? Position.Down
                                : Position.Up;

                            result[resultKey].Add(new TargetPosition(todo.x, todo.y, finishPosition, nextDistance - 1));
                        }
                        else
                        {
                            todos.Enqueue((nextOuterXY.x, nextOuterXY.y, nextPosition, nextDistance), nextDistance);
                        }
                    }
                }
            }
        }

        for (var i = 0; i <= maxXY; i++)
        {
            Explore(0, i, Position.Left);
            Explore(i, 0, Position.Up);
            Explore(maxXY, i, Position.Right);
            Explore(i, maxXY, Position.Down);
        }

        this.cache[(room, recursionLevel)] = result;

        return result;
    }

    private Dictionary<char, Room> Parse(string[] lines)
    {
        var result = new Dictionary<char, Room>();
        Room room = null;
        List<string> roomLines = [];

        void FinishRoom()
        {
            if (room == null)
            {
                return;
            }

            room.Mundane = roomLines.Select(x => x.ToCharArray()).ToArray();
            room.BuildMundaneDistances();
            roomLines = [];
            result.Add(room.Name, room);
            room = null;
        }

        foreach (var line in lines)
        {
            if (line.StartsWith("Room \""))
            {
                FinishRoom();
                room = new Room { Name = line["Room \"".Length] };
                roomLines = [];
            }
            else if (string.IsNullOrWhiteSpace(line))
            {
                if (roomLines.Any())
                {
                    if (room.Recursive == null)
                    {
                        room.Recursive = roomLines.Select(x => x.ToCharArray()).ToArray();
                        roomLines = [];
                    }
                    else
                    {
                        FinishRoom();
                    }
                }
            }
            else
            {
                roomLines.Add(line);
            }
        }

        FinishRoom();

        return result;
    }

    public enum Position
    {
        Left,
        Right,
        Up,
        Down,
    }

    public struct StartPosition(int x, int y, Position position)
    {
        public int X => x;
        public int Y => y;
        public Position Position => position;

        public override string ToString()
        {
            return $"({this.X}, {this.Y}, {this.Position})";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || obj is not StartPosition)
            {
                return false;
            }

            var other = (StartPosition)obj;
            return this.X == other.X && this.Y == other.Y && this.Position == other.Position;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(this.X, this.Y, this.Position);
        }
    }

    public struct TargetPosition(int x, int y, Position position, long distance)
    {
        public int X => x;
        public int Y => y;
        public Position Position => position;
        public long Distance => distance;

        public override string ToString()
        {
            return $"({this.X}, {this.Y}, {this.Position}, {this.Distance})";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || obj is not StartPosition)
            {
                return false;
            }

            var other = (StartPosition)obj;
            return this.X == other.X && this.Y == other.Y && this.Position == other.Position && this.Distance == distance;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(this.X, this.Y, this.Position, this.Distance);
        }
    }

    public class Room
    {
        public char Name { get; set; }

        public char[][] Recursive { get; set; }

        public char[][] Mundane { get; set; }

        public Dictionary<StartPosition, List<TargetPosition>> MundaneDistances { get; set; }

        public void BuildMundaneDistances()
        {
            this.MundaneDistances = [];
            var maxXY = this.Mundane.Length - 1;

            void Explore(int startX, int startY, Position startPosition)
            {
                if (this.Mundane[startY][startX] != '.')
                {
                    return;
                }

                var start = new StartPosition(startX, startY, startPosition);
                var done = new HashSet<(int x, int y)>();
                var todos = new List<(int x, int y, int distance)> { (startX, startY, 0) };

                void AddTodoIfNotDoneSpace(int x, int y, int distance)
                {
                    if (x < 0 || y < 0 || x > maxXY || y > maxXY || done.Contains((x, y)))
                    {
                        return;
                    }

                    if (this.Mundane[y][x] == '.')
                    {
                        todos.Add((x, y, distance));
                    }
                }

                while (todos.Any())
                {
                    var todo = todos[0];
                    todos.RemoveAt(0);
                    done.Add((todo.x, todo.y));

                    if ((todo.x != startX || todo.y != startY) && (todo.x == 0 || todo.y == 0 || todo.x == maxXY || todo.y == maxXY))
                    {
                        var targetPosition = todo.x == 0 ? Position.Left
                            : todo.x == maxXY ? Position.Right
                            : todo.y == 0 ? Position.Up
                            : Position.Down;

                        this.MundaneDistances.TryAdd(start, []);
                        this.MundaneDistances[start].Add(new TargetPosition(todo.x, todo.y, targetPosition, todo.distance));
                    }

                    AddTodoIfNotDoneSpace(todo.x - 1, todo.y, todo.distance + 1);
                    AddTodoIfNotDoneSpace(todo.x + 1, todo.y, todo.distance + 1);
                    AddTodoIfNotDoneSpace(todo.x, todo.y - 1, todo.distance + 1);
                    AddTodoIfNotDoneSpace(todo.x, todo.y + 1, todo.distance + 1);
                }
            }

            for (var i = 0; i <= maxXY; i++)
            {
                Explore(0, i, Position.Left);
                Explore(i, 0, Position.Up);
                Explore(maxXY, i, Position.Right);
                Explore(i, maxXY, Position.Down);
            }
        }
    }
}
