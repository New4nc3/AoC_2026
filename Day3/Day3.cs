using System.Numerics;

namespace AoC_2026
{
    public class Day3 : SolutionBase
    {
        private static readonly char WALL = '#';
        private readonly List<Point> _points = new List<Point>();
        private int _rows, _cols;

        protected override void ParseLines()
        {
            _rows = Lines.Length;
            _cols = Line.Length;
            _points.Clear();

            for (var i = 0; i < _rows; ++i)
                for (var j = 0; j < _cols; ++j)
                    if (Lines[i][j] == WALL)
                        _points.Add(new Point(i, j));
        }

        public override void Part1()
        {
            var totalSquares = 0;

            foreach (var point in _points)
                totalSquares += CheckForSquares(point);

            Console.WriteLine($"Part 1. Map contains {totalSquares} squares");

            int CheckForSquares(Point point)
            {
                int rowIdx = point.X, colIdx = point.Y;
                var iterationsCount = Math.Min(_rows - rowIdx - 1, _cols - colIdx - 1);
                var squares = 0;

                for (var i = 1; i <= iterationsCount; ++i)
                    if (Lines[rowIdx][colIdx + i] == WALL
                        && Lines[rowIdx + i][colIdx] == WALL
                        && Lines[rowIdx + i][colIdx + i] == WALL)
                        ++squares;

                return squares;
            }
        }

        public override void Part2()
        {
            var pointsCount = _points.Count;
            var totalSquares = 0;

            for (var i = 0; i < pointsCount - 1; ++i)
                for (var j = i + 1; j < pointsCount; ++j)
                    if (IsSquareWithDiagonals(_points[i], _points[j]))
                        ++totalSquares;

            // Exclude duplicates made by upper-right corner
            totalSquares /= 2;

            Console.WriteLine($"Part 2. Now map contains {totalSquares} squares in total");

            bool IsSquareWithDiagonals(Point a, Point d)
            {
                var ad = a.VectorTo(d);
                var halfAD = ad / 2;

                var rightVector = new Point(-halfAD.Y, halfAD.X);
                var leftVector = new Point(halfAD.Y, -halfAD.X);

                var middle = a + halfAD;
                var b = middle + rightVector;

                if (!IsValidCorner(b) || Lines[b.X][b.Y] != WALL)
                    return false;
                
                var c = middle + leftVector;
                if (!IsValidCorner(c) || Lines[c.X][c.Y] != WALL)
                    return false;

                return true;
            }

            bool IsValidCorner(Point point) =>
                point.X >= 0 && point.X < _rows &&
                point.Y >= 0 && point.Y < _cols;
        }
    }
}
