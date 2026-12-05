using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Day2
{
    public static class Day2
    {
        public static string Run()
        {
            string waypoints = "roygbv";
            var waypointsArray = waypoints.ToCharArray();

            string text = File.ReadAllText(Path.Combine(nameof(Day2), "input.txt"));
            var charArray = text.ToCharArray();

            var pos = 0;
            int result = 0;

            foreach (var letter in charArray)
            {
                for (int step = 1; step <= waypointsArray.Length; step++)
                {
                    int i = (pos + step) % waypointsArray.Length;

                    if (letter == waypointsArray[i])
                    {
                        result += step;
                        pos = i;
                        break;
                    }
                }
            }

            return result.ToString();
        }
    }
}
