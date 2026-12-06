namespace AdventOfCode
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine($"Day1 ascending: {Day1.Day1.Run("desc")}");
            Console.WriteLine($"Day1 descending: {Day1.Day1.Run("asc")}");
            Console.WriteLine($"Day2 unsorted: {Day2.Day2.Run(false)}");
            Console.WriteLine($"Day2 sorted: {Day2.Day2.Run(true)}");
        }
    }
}