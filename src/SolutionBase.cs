namespace AoC_2026
{
    public abstract class SolutionBase : ITask
    {
        protected string? Filename;

        public void Init(string filename) =>
            Filename = filename;

        public abstract void Part1();
        public abstract void Part2();
    }
}
