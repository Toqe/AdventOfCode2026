using System.Security.Cryptography.X509Certificates;

public class Day12
{
    public void Run1()
    {
        var demoInput = DataHelper.GetLines("day12demo.txt");
        var demoRooms = this.Parse(demoInput);
        var demoResult = this.GetMinimumDistance(demoRooms['T'], demoRooms, 0);
        Console.WriteLine("demo result = " + demoResult);

        var input = DataHelper.GetLines("day12.txt");
        var rooms = this.Parse(input);
        var result = this.GetMinimumDistance(rooms['T'], rooms, 0);
        Console.WriteLine("result = " + result);
    }

    public void Run2()
    {

    }

    private long GetMinimumDistance(Room room, Dictionary<char, Room> rooms, int level)
    {
        Dictionary<(int x, int y, Position position), List<(int x, int y, Position position, int distance)>> result = [];
        var maxXY = room.Recursive.Length - 1;

        void Explore(int startX, int startY, Position startPosition)
        {
            var done = new HashSet<(int x, int y, Position position)>();
            var todos = new PriorityQueue<(int x, int y, Position position, int distance), int>();
            todos.Enqueue((startX, startY, startPosition, 0), 0);

            while (todos.Count > 0)
            {
                var todo = todos.Dequeue();
                done.Add((todo.x, todo.y, todo.position));

                var mundaneName = room.Recursive[todo.y][todo.x];

                KeyValuePair<(int x, int y), List<(int x, int y, int distance)>>? GetStartPosition()
                {
                    switch (todo.position)
                    {
                        case Position.Left:
                            if (rooms[mundaneName].MundaneDistances.Keys.Any(k => k.x == 0))
                            {
                                return rooms[mundaneName].MundaneDistances.First(k => k.Key.x == 0);
                            }

                            break;

                        case Position.Right:
                            if (rooms[mundaneName].MundaneDistances.Keys.Any(k => k.x == maxXY))
                            {
                                return rooms[mundaneName].MundaneDistances.First(k => k.Key.x == maxXY);
                            }

                            break;

                        case Position.Up:
                            if (rooms[mundaneName].MundaneDistances.Keys.Any(k => k.y == 0))
                            {
                                return rooms[mundaneName].MundaneDistances.First(k => k.Key.y == 0);
                            }

                            break;

                        case Position.Down:
                            if (rooms[mundaneName].MundaneDistances.Keys.Any(k => k.y == maxXY))
                            {
                                return rooms[mundaneName].MundaneDistances.First(k => k.Key.y == maxXY);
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
                        var nextPosition = innerTargetPosition.x == 0 ? Position.Right 
                            : innerTargetPosition.x == maxXY ? Position.Left
                            : innerTargetPosition.y == 0 ? Position.Down
                            : Position.Up;

                        (int x, int y) nextOuterXY = nextPosition == Position.Left ? (todo.x + 1, todo.y)
                            : nextPosition == Position.Right ? (todo.x - 1, todo.y)
                            : nextPosition == Position.Down ? (todo.x, todo.y - 1)
                            : (todo.x, todo.y + 1);

                        var nextDistance = todo.distance + innerTargetPosition.distance + 1;

                        if (nextOuterXY. x < 0 || nextOuterXY.y < 0 || nextOuterXY.x > maxXY || nextOuterXY.y > maxXY)
                        {
                            result.TryAdd((startX, startY, startPosition), []);

                            var finishPosition = nextPosition == Position.Left ? Position.Right
                                : nextPosition == Position.Right ? Position.Left
                                : nextPosition == Position.Up ? Position.Down
                                : Position.Up;

                            result[(startX, startY, startPosition)].Add((todo.x, todo.y, finishPosition, nextDistance - 1));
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

        var resultItem = result
            .Where(kv => kv.Key.x == 0 && kv.Key.position == Position.Left)
            .SelectMany(x => x.Value)
            .Where(v => v.x == maxXY && v.position == Position.Right)
            .OrderByDescending(v => v.distance)
            .FirstOrDefault();

        return resultItem.distance;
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

    public class Room
    {
        public char Name { get; set; }

        public char[][] Recursive { get; set; }

        public char[][] Mundane { get; set; }

        public Dictionary<(int x, int y), List<(int x, int y, int distance)>> MundaneDistances { get; set; }

        public void BuildMundaneDistances()
        {
            this.MundaneDistances = [];
            var maxXY = this.Mundane.Length - 1;

            void Explore(int startX, int startY)
            {
                if (this.Mundane[startY][startX] != '.')
                {
                    return;
                }

                var start = (startX, startY);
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
                        this.MundaneDistances.TryAdd(start, []);
                        this.MundaneDistances[start].Add(todo);
                    }

                    AddTodoIfNotDoneSpace(todo.x - 1, todo.y, todo.distance + 1);
                    AddTodoIfNotDoneSpace(todo.x + 1, todo.y, todo.distance + 1);
                    AddTodoIfNotDoneSpace(todo.x, todo.y - 1, todo.distance + 1);
                    AddTodoIfNotDoneSpace(todo.x, todo.y + 1, todo.distance + 1);
                }
            }

            for (var i = 0; i <= maxXY; i++)
            {
                Explore(0, i);
                Explore(i, 0);
                Explore(maxXY, i);
                Explore(i, maxXY);
            }
        }
    }
}
