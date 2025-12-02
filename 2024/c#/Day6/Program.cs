var input = File.ReadAllLines("Day6.txt");

// 0 = free, 1 = obstacle
var guard = new Position();
bool[,] map = new bool[input.Length, input[0].Length];
for (var r = 0; r < input.Length; r++)
{
    for (var c = 0; c < input[0].Length; c++)
    {
        var spot = input[r][c];
        if (IsGuard(spot))
        {
            guard.X = c;
            guard.Y = r;
            guard.Direction = spot;
        }

        map[r, c] = spot == '#';
    }
}

var sum = 0;
while (guard.X >= 0 
    && guard.X < input[0].Length
    && guard.Y >= 0 
    && guard.Y < input.Length)
{
    var moveValue = guard.Move(map);
    sum += moveValue;
}
Console.WriteLine($"Part 1: {sum}");
return;

var directions = new[] { '^', '>', 'v', '<' };
bool IsGuard(char c) => directions.Contains(c);

struct Position
{
    public int X { get; set; }
    public int Y { get; set; }
    public char Direction { get; set; }

    public int Move(bool[,] map)
    {
        switch (Direction)
        {
            case '^':
                break;
                var nextPt = map[Y, X];
                if (nextPt)
                {
                    Direction = directions[directions.IndexOf(Direction) + 1];
                }
        }
    }
}

enum Direction
{
    Up,
    Down,
    Left,
    Right
}