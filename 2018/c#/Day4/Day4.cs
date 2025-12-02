using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace AdventOfCode2018
{
    public class Day4A : IPuzzle
    {
        private static Regex ShiftStartPattern = new Regex(@"\[(?<timestamp>\d{4}-\d{2}-\d{2} \d{2}:\d{2})\] Guard #(?<id>\d+) begins shift", RegexOptions.Compiled);
        private static Regex SleepStartPattern = new Regex(@"\[(?<timestamp>\d{4}-\d{2}-\d{2} \d{2}:\d{2})\] falls asleep", RegexOptions.Compiled);
        private static Regex SleepEndPattern = new Regex(@"\[(?<timestamp>\d{4}-\d{2}-\d{2} \d{2}:\d{2})\] wakes up", RegexOptions.Compiled);

        public void Execute() 
        {
            IOrderedEnumerable<string> rawRecords = null;
            using(var file = File.OpenText("day4/input.txt")) 
            {
                rawRecords = file.ReadToEnd().Split(Environment.NewLine).OrderBy(r => r);
            }

            var parsedRecords = new List<ObservationRecord>();
            var currentGuardId = -1;
            foreach(var record in rawRecords) 
            {
                Match match = null;
                if((match = ShiftStartPattern.Match(record)).Success) 
                {
                    currentGuardId = int.Parse(match.Groups["id"].Value);
                    parsedRecords.Add(new ObservationRecord 
                    {
                        Timestamp = DateTime.ParseExact(match.Groups["timestamp"].Value, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                        GuardId = currentGuardId,
                        Type = RecordType.ShiftStart
                    });
                }
                else if((match = SleepStartPattern.Match(record)).Success) 
                {
                    parsedRecords.Add(new ObservationRecord 
                    {
                        Timestamp = DateTime.ParseExact(match.Groups["timestamp"].Value, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                        GuardId = currentGuardId,
                        Type = RecordType.SleepStart
                    });
                }
                else if((match = SleepEndPattern.Match(record)).Success) 
                {
                    parsedRecords.Add(new ObservationRecord 
                    {
                        Timestamp = DateTime.ParseExact(match.Groups["timestamp"].Value, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                        GuardId = currentGuardId,
                        Type = RecordType.SleepEnd
                    });
                }
            }

            var dateCount = parsedRecords.Count; // this... isn't ideal. it works, but over-allocates the number of rows 

            // 2d matrix. rows are days. columns are minutes. data: 0 for awake, guard id for asleep.
            var sleepMatrix = new int[dateCount, 60];
            
            var rowIndex = -1;
            var lastSleepStartMinute = -1;
            foreach(var record in parsedRecords.OrderBy(r => r.Timestamp)) 
            {
                switch(record.Type)
                {
                    case RecordType.ShiftStart:
                        rowIndex++;
                        break;
                    case RecordType.SleepStart:
                        lastSleepStartMinute = record.Minute;
                        break;
                    case RecordType.SleepEnd:
                        for(int i = record.Minute - 1; i >= lastSleepStartMinute; i--) 
                        {
                            sleepMatrix[rowIndex, i] = record.GuardId;
                        }
                        break;
                }
            }

            // first, find the guard id
            var guardSleepCounts = new Dictionary<int, int>();
            for(var i = 0; i < dateCount; i++) 
            {
                for(var j = 0; j < 60; j++) 
                {
                    if(sleepMatrix[i, j] == 0)
                        continue;

                    var guardId = sleepMatrix[i, j];
                    if(guardSleepCounts.ContainsKey(guardId)) 
                    {
                        guardSleepCounts[guardId]++;
                    }
                    else 
                    {
                        guardSleepCounts[guardId] = 1;
                    }
                }
            }

            var sleepiestGuardId = guardSleepCounts.OrderByDescending(i => i.Value).First().Key;

            // and now... the minute
            var sleepiestMinute = -1;
            var maxSleepCount = 0;
            for(var i = 0; i < 60; i++) 
            {
                var sleepCount = 0;
                for(int j = 0; j < dateCount; j++) 
                {
                    if(sleepMatrix[j, i] != sleepiestGuardId) continue;

                    sleepCount++;

                    if(sleepCount > maxSleepCount) 
                    {
                        sleepiestMinute = i;
                        maxSleepCount = sleepCount;
                    }
                }
            }

            Console.WriteLine(sleepiestGuardId * sleepiestMinute);
        }
    }

    public class ObservationRecord 
    {
        public DateTime Date => Timestamp.Date;
        public int Minute => Timestamp.Minute;

        public DateTime Timestamp { get; set; }
        public int GuardId { get; set; }
        public RecordType Type { get; set; }
    }

    public enum RecordType 
    {
        ShiftStart,
        SleepStart,
        SleepEnd
    }
}