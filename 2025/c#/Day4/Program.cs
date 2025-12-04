var input = File.ReadAllLines("Day4.txt");

var grid = new bool[input.Length + 2, input[0].Length + 2];

for (var r = 0; r < input.Length; r++)
{
    for (var c = 0; c < input[0].Length; c++)
    {
        if (input[r][c] == '@')
        {
            grid[r + 1, c + 1] = true;
        }
    }
}

var accessibleRollCount = CountRemovable(false);
Console.WriteLine($"Part 1: {accessibleRollCount}");

var removableRollCount = 0;
while (HasAnyRemovable())
{
    removableRollCount += CountRemovable(true);
}
Console.WriteLine($"Part 2: {removableRollCount}");

return;

bool HasAnyRemovable()
{
    for (var r = 0; r < input.Length; r++)
    {
        for (var c = 0; c < input[0].Length; c++)
        {
            if (grid[r + 1, c + 1] && IsEligible(r + 1, c + 1))
            {
                return true;
            }
        }
    }

    return false;
}

int CountRemovable(bool remove)
{
    var rollCount = 0;
    var removable = new List<(int, int)>();
    for (var r = 0; r < input.Length; r++)
    {
        for (var c = 0; c < input[0].Length; c++)
        {
            if (grid[r + 1, c + 1] && IsEligible(r + 1, c + 1))
            {
                rollCount++;
                removable.Add((r + 1, c + 1));
            }
        }
    }

    if (remove)
    {
        foreach (var coord in removable)
        {
            grid[coord.Item1, coord.Item2] = false;
        }
    }
    
    return rollCount;
}

bool IsEligible(int r, int c)
{
    var neighborCount = 0;

    if (grid[r - 1, c - 1])
        neighborCount++;

    if (grid[r - 1, c])
        neighborCount++;

    if (grid[r - 1, c + 1])
        neighborCount++;
    
    if (grid[r, c - 1])
        neighborCount++;

    if (grid[r, c + 1])
        neighborCount++;
    
    if (grid[r + 1, c - 1])
        neighborCount++;

    if (grid[r + 1, c])
        neighborCount++;

    if (grid[r + 1, c + 1])
        neighborCount++;
    
    return neighborCount < 4;
}