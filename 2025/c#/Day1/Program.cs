var input = File.ReadAllLines("Day1.txt");

var position = 50;
var part1Password = 0;
foreach (var line in input)
{
    var direction = line[0];
    var moveBy = int.Parse(line[1..]);

    position = (direction == 'L' ? position - moveBy : position + moveBy) % 100;

    if (position == 0)
    {
        part1Password++;
    }
}

Console.WriteLine($"Part 1: {part1Password}");