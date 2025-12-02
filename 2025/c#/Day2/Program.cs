var input = File.ReadAllLines("Day2.txt")[0];
var ranges = input.Split(",").Select(r =>
{
    var range = r.Split("-");
    return (long.Parse(range[0]), long.Parse(range[1]));
}).ToList();

long sum = 0;
foreach (var range in ranges)
{
    for (var i = range.Item1; i <= range.Item2; i++)
    {
        sum += CheckId(i);
    }
}

Console.WriteLine($"Part 1: {sum}");
return;

long CheckId(long id)
{
    var strId = id.ToString();
    var midpoint = strId.Length / 2;
    return strId[..midpoint] == strId[(midpoint)..]
        ? id
        : 0;
}