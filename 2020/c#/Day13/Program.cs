using System;
using System.IO;
using System.Linq;

namespace Day13
{
    class Program
    {
        static void Main(string[] args)
        {
            var input = File.ReadAllLines("input.txt");

            var busData = input[1].Split(",");
            var busIds = busData.Where(c => c != "x").Select(c => int.Parse(c));

            // Part 1
            var arrivalTime = int.Parse(input[0]);
            var minWait = int.MaxValue;
            var busId = 0;
            foreach(var id in busIds)
            {
                var wait = id - (arrivalTime % id);
                if(wait < minWait)
                {
                    minWait = wait;
                    busId = id;
                }
            }
            Console.WriteLine("Part 1: " + (minWait * busId));

            // Part 2
            var found = false;
            long firstBusDepartureTime = busIds.First();

            do 
            {
                long increment = busIds.First();
                var currentTime = firstBusDepartureTime;
                var tryAgain = false;
                for(var i = 1; i < busData.Count(); i++)
                {
                    currentTime++;

                    if(!int.TryParse(busData[i], out var id))
                    {
                        continue;
                    }

                    if(currentTime % id == 0)
                    {
                        increment *= id;
                    }
                    else 
                    {
                        firstBusDepartureTime += increment;
                    }
                }
            } while (!found)
            // https://www.reddit.com/r/adventofcode/comments/kc4njx/2020_day_13_solutions/gfnwnf3/?utm_source=reddit&utm_medium=web2x&context=3


            // long increment = busIds.Aggregate(1, (x, y) => x * y);
            // long firstBusDepartureTime = busIds.First();

            // bool found = false;
            // while(!found)
            // {
            //     var currentTime = firstBusDepartureTime;
            //     var tryAgain = false;
            //     for(var i = 1; i < busData.Count(); i++)
            //     {
            //         currentTime++;

            //         var bus = busData[i];
            //         if(bus == "x")
            //         {
            //             continue;
            //         }

            //         var id = int.Parse(bus);
            //         if(currentTime % id != 0)
            //         {
            //             firstBusDepartureTime += increment;
            //             tryAgain = true;
            //             break;
            //         }
            //     }
            //     found = !tryAgain;
            // }
            Console.WriteLine("Part 2: " + firstBusDepartureTime);
        }
    }
}
