var input = File.ReadAllLines("Day5.txt");

var ranges = input.Where(line => line.Contains('-')).Select(line =>
{
    var ends = line.Split('-');
    return (long.Parse(ends[0]), long.Parse(ends[1]));
}).OrderBy(r => r.Item1).ToList();

var freshCount = input.Where(line => !string.IsNullOrEmpty(line) && !line.Contains('-'))
    .Select(long.Parse)
    .Count(id => ranges.Any(range => range.Item1 <= id && id <= range.Item2));

Console.WriteLine($"Part 1: {freshCount}");

var overlapFound = true;
while (overlapFound)
{
    overlapFound = false;
    var flatList = new List<(long, long)>();

    for (var i = 0; i < ranges.Count - 1; i++)
    {
        if (ranges[i].Item2 >= ranges[i + 1].Item1)
        {
            overlapFound = true;
            flatList.Add(ranges[i].Item2 > ranges[i + 1].Item2 
                ? ranges[i] // Range[i+1] fully contained in range[i]
                : (ranges[i].Item1, ranges[i + 1].Item2));
            i++; // skip next since we just handled it
        }
        else
        {
            flatList.Add(ranges[i]);

            if (i == ranges.Count - 2)
            {
                // don't forget the last item if it wasn't handled as part of a previous range via overlap
                flatList.Add(ranges[i + 1]);
            }
        }
    }

    ranges = flatList;
}

var freshIdCount = ranges.Aggregate((long)0, (acc, curr) => acc + (curr.Item2 - curr.Item1) + 1);
Console.WriteLine($"Part 2: {freshIdCount}");