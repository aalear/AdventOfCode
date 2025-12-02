using System;
using System.IO;

namespace Day11
{
    class Program
    {
        static Seat[,] grid;
        static int gridWidth, gridHeight;

        static void Main(string[] args)
        {
            var input = File.ReadAllLines("input.txt");

            gridWidth = input[0].Length;
            gridHeight = input.Length;
            grid = new Seat[gridHeight, gridWidth];

            for(var i = 0; i < gridHeight; i++)
            {
                for(var j = 0; j < gridWidth; j++)
                {
                    grid[i, j] = new Seat { Value = input[i][j] };
                }
            }

            var prevCount = 0;
            var newCount = RefreshGrid();
            if(newCount == prevCount)
            {
                Console.WriteLine("Part 1: " + newCount);
            }
        }

        static int RefreshGrid()
        {
            var newGrid = new Seat[gridHeight, gridWidth];

            for(var i = 0; i < gridHeight; i++)
            {
                for(var j = 0; j < gridWidth; j++)
                {

                }
            }

            grid = newGrid;

            return OccupiedCount();
        }

        static int OccupiedCount()
        {
            var count = 0;

            for(var i = 0; i < gridHeight; i++)
            {
                for(var j = 0; j < gridWidth; j++)
                {
                    if(grid[i, j].IsOccupied)
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }

    class Seat
    {
        public char Value { get; set; }
        public bool IsOccupied => !IsFloor && Value == '#';
        public bool IsFree => !IsFloor && Value == 'L';
        public bool IsFloor => Value == '.';
    }
}
