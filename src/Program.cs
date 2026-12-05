namespace AoC_2026
{
    class Program
    {
        private static readonly string INPUT_FORMATTED = "../Inputs/day{0}.txt";
        private static readonly string TEST_FORMATTED = "../Inputs/test{0}.txt";

        private static readonly string TEST_FLAG = "-t";

        public static void Main(string[] args)
        {
            Console.Title = "Advent of Code 2026";

            var puzzles = new List<SolutionBase>
            {
                new Day1(),
                new Day2(),
                new Day3(),
                new Day4(),
            };

            var testRun = args?.Contains(TEST_FLAG) ?? false;
            // testRun = true;
            var input = testRun ? TEST_FORMATTED : INPUT_FORMATTED;
            var count = puzzles.Count;

            for (var i = 0; i < count; ++i)
            {
                Console.WriteLine($"Day {i + 1}");
                var current = puzzles[i];

                current.Init(string.Format(input, i + 1));
                current.Part1();
                current.Part2();

                Console.WriteLine();
            }
        }
    }
}
