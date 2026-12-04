namespace AoC_2026
{
    public abstract class SolutionBase
    {
        protected string Line => Lines.FirstOrDefault() ?? string.Empty;
        protected string[] Lines { get; private set; } = Array.Empty<string>();

        public void Init(string filename)
        {
            Lines = File.ReadAllLines(filename);

            ParseLines();
        }

        public abstract void Part1();
        public abstract void Part2();

        protected virtual void ParseLines() { }
    }
}
