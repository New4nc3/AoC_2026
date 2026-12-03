namespace AoC_2026
{
    public class Day1 : SolutionBase
    {
        private static readonly Dictionary<int, int> Ids = new Dictionary<int, int>();

        public override void Part1()
        {
            using (StreamReader sr1 = new StreamReader(Filename))
            {
                string line;
                while ((line = sr1.ReadLine()) != null)
                {
                    var value = Convert.ToInt32(line);

                    if (Ids.ContainsKey(value))
                        ++Ids[value];
                    else
                        Ids[value] = 1;
                }
            }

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

        private static int Multiply(IEnumerable<int> ints)
        {
            var result = 1;
            foreach (var id in ints)
                result *= id;

            return result;
        }
    }
}
