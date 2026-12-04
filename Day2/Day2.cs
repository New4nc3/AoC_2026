namespace AoC_2026
{
    public class Day2 : SolutionBase
    {
        private static readonly Dictionary<char, int> Waypoints = new Dictionary<char, int>
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };

        private static readonly Dictionary<char, int> PrioritiesOrder = new Dictionary<char, int>
        {
            { 'r', 0 },
            { 'v', 1 },
            { 'b', 2 },
            { 'g', 3 },
            { 'y', 4 },
            { 'o', 5 },
        };

        public override void Part1()
        {
            var totalDistance = CalculateDistance(Line);
            Console.WriteLine($"Part 1. Total traveled distance is {totalDistance}");
        }

        public override void Part2()
        {
            var longestProgram = new string(Line
                .OrderBy(x => PrioritiesOrder[x])
                .ToArray());

            var totalDistance = CalculateDistance(longestProgram);
            Console.WriteLine($"Part 2. Now total traveled distance is {totalDistance}");
        }

        private static int CalculateDistance(string program)
        {
            var waypointsCount = Waypoints.Count;
            var length = program.Length;
            var carretPosition = 0;
            var totalDistance = 0;

            for (var i = 0; i < length; ++i)
            {
                var current = program[i];
                var currentIndex = Waypoints[current];

                if (carretPosition < currentIndex)
                {
                    totalDistance += currentIndex - carretPosition;
                    carretPosition = currentIndex;
                }
                else if (carretPosition == currentIndex)
                {
                    totalDistance += waypointsCount;
                }
                else
                {
                    var diff = carretPosition - currentIndex;
                    carretPosition -= diff;
                    totalDistance += waypointsCount - diff;
                }
            }

            return totalDistance;
        }
    }
}
