namespace AdventOfCode.Day1
{
    public static class Day1
    {
        public static string Run(string order = "desc")
        {
            string text = File.ReadAllText(Path.Combine(nameof(Day1), "input.txt"));
            var splitString = text.Split(["\r\n", "\r", "\n"], StringSplitOptions.None);

            var dict = new Dictionary<int, int>();
            foreach (var s in splitString)
            {
                if (int.TryParse(s, out int num))
                {
                    if (dict.TryGetValue(num, out int value1))
                    {
                        dict[num] = ++value1;
                    }
                    else
                    {
                        dict[num] = 1;
                    }
                }
            }

            var sortedDict = new Dictionary<int, int>();

            if (order is "asc")
            {
                sortedDict = dict.OrderBy(key => key.Value).ToDictionary(key => key.Key, value => value.Value);

            }
            else
            {
                sortedDict = dict.OrderByDescending(key => key.Value).ToDictionary(key => key.Key, value => value.Value);
            }


            var first3 = sortedDict.Take(3).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            int result = 1;

            foreach (var k in first3.Keys.ToList())
            {
                var key = k;
                result *= key;
            }

            return result.ToString();
        }
    }
}
