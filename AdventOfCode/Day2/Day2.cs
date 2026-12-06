using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Day2
{
    public static class Day2
    {
        public static string Run(bool sort)
        {
            string waypoints = "roygbv";
            var waypointsArray = waypoints.ToCharArray();

            string text = File.ReadAllText(Path.Combine(nameof(Day2), "input.txt"));

            var charArray = text.ToCharArray();

            if (sort)
            {
                int waypointsPosition = waypointsArray.Length- 1;

                Dictionary<char, int> dict = new Dictionary<char, int>();

                foreach (var c in charArray)
                {
                    if (dict.ContainsKey(c))
                    {
                        dict[c]++;
                    }
                    else
                    {
                        dict[c] = 1;
                    }
                }

                charArray = [];

                while (waypointsPosition >= 0)
                {
                    var kvp = dict.FirstOrDefault(x => x.Key == waypointsArray[(waypointsPosition + 1) % waypointsArray.Length]);
                    if (kvp.Key != default(char))
                    {
                        foreach (var c in Enumerable.Repeat(kvp.Key, kvp.Value))
                        {
                            charArray = charArray.Append(c).ToArray();
                        }
                    }
                    waypointsPosition--;
                }
            }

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
