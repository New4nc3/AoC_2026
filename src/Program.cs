namespace AoC_2026
{
    class Program
    {
        private static readonly string INPUT_FORMATTED = "../Inputs/day{0}.txt";

        public static void Main(string[] args)
        {
            Console.WriteLine("Hello from Advent of Code");

            var puzzles = new List<SolutionBase>
            {
                new Day1(),
            };

            for (var i = 0; i < puzzles.Count; ++i)
                puzzles[i].Init(string.Format(INPUT_FORMATTED, i + 1));

            foreach (var day in puzzles)
            {
                day.Part1();
                day.Part2();
            }
        }
    }
}
