namespace AoC_2026
{
    class Program
    {
        private static readonly string INPUT_FORMATTED = "../Inputs/day{0}.txt";
        // private static readonly string TEST_FORMATTED = "../Inputs/test{0}.txt";

        public static void Main(string[] args)
        {
            Console.Title = "Advent of Code 2026";

            var puzzles = new List<SolutionBase>
            {
                new Day1(),
                new Day2(),
            };

            var count = puzzles.Count;
            for (var i = 0; i < count; ++i)
            {
                Console.WriteLine($"Day {i + 1}");
                var current = puzzles[i];

                current.Init(string.Format(INPUT_FORMATTED, i + 1));
                current.Part1();
                current.Part2();

                Console.WriteLine();
            }
        }
    }
}
