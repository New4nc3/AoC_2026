namespace AoC_2026
{
    public class Day1 : SolutionBase
    {
        private static Dictionary<int, int> Ids = new Dictionary<int, int>();

        protected override void ParseLines()
        {
            Ids = Lines
                .Select(x => Convert.ToInt32(x))
                .GroupBy(x => x)
                .ToDictionary(x => x.Key, x => x.Count());
        }

        public override void Part1()
        {
            var top3 = Ids.OrderByDescending(x => x.Value)
                .Take(3)
                .Select(x => x.Key);

            var result = Multiply(top3);

            Console.WriteLine($"Part 1. Multiplying of 3 most common ids is {result}");
        }

        public override void Part2()
        {
            var leastTop3 = Ids.OrderBy(x => x.Value)
                .Take(3)
                .Select(x => x.Key);

            var result = Multiply(leastTop3);

            Console.WriteLine($"Part 2. Multiplying of 3 least common ids is {result}");
        }

        private static long Multiply(IEnumerable<int> ints)
        {
            long result = 1;
            foreach (var id in ints)
                result *= id;

            return result;
        }
    }
}
