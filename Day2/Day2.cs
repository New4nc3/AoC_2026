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

        public override void Part1()
        {
            var waypointsCount = Waypoints.Count;
            var length = Line.Length;
            var carretPosition = 0;
            var totalDistance = 0;

            for (var i = 0; i < length; ++i)
            {
                var current = Line[i];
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

            Console.WriteLine($"Part 1. Total traveled distance is {totalDistance}");
        }

        public override void Part2()
        {
            Console.WriteLine("Part 2. ");
        }
    }
}
