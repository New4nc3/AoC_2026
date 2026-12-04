namespace AoC_2026
{
    public class Day3 : SolutionBase
    {
        private static readonly char WALL = '#';

        public override void Part1()
        {
            var totalSquares = 0;
            var rows = Lines.Length;
            var cols = Line.Length;

            for (var i = 0; i < rows - 1; ++i)
            {
                for (var j = 0; j < cols - 1; ++j)
                {
                    if (Lines[i][j] == WALL)
                    {
                        totalSquares += CheckForSquares(i, j);
                    }
                }
            }

            Console.WriteLine($"Part 1. Map contains {totalSquares} squares");

            int CheckForSquares(int rowIdx, int colIdx)
            {
                var squares = 0;
                var iterationsCount = Math.Min(rows - rowIdx - 1, cols - colIdx - 1);

                for (var i = 1; i <= iterationsCount; ++i)
                {
                    if (Lines[rowIdx][colIdx + i] == WALL 
                        && Lines[rowIdx + i][colIdx] == WALL
                        && Lines[rowIdx + i][colIdx + i] == WALL)
                        ++squares;
                }

                return squares;
            }
        }

        public override void Part2()
        {
            Console.WriteLine($"Part 2.");
        }
    }
}
