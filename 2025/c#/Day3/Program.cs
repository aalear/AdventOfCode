var input = File.ReadAllLines("Day3.txt");

var part1joltage = 0;
foreach (var bank in input)
{
    var battery = bank.ToCharArray().Select(b => b - '0').ToList();

    var max = 0;
    for (var i = 0; i < battery.Count - 1; i++)
    {
        for (var j = i + 1; j < battery.Count; j++)
        {
            var testVal = battery[i] * 10 + battery[j];
            if (testVal > max)
            {
                max = testVal;
            }
        }
    }
    
    part1joltage += max;
}

Console.WriteLine($"Part 1: {part1joltage}");