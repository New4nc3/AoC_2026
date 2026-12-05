namespace AoC_2026
{
    public struct Point
    {
        public int X { get; private set; }
        public int Y { get; private set; }

        public Point(int x, int y) =>
            (X, Y) = (x, y);

        public Point VectorTo(Point another) =>
            another - this;

        public static Point operator +(Point a, Point b) =>
            new Point(a.X + b.X, a.Y + b.Y);

        public static Point operator -(Point a, Point b) =>
            new Point(a.X - b.X, a.Y - b.Y);

        public static Point operator *(Point a, int multiplier) =>
            new Point(a.X * multiplier, a.Y * multiplier);

        public static Point operator /(Point a, int divider) =>
            new Point((int)Math.Round(a.X / (double)divider), (int)Math.Round(a.Y / (double)divider));
    }
}
