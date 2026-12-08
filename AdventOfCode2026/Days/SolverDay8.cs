using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay8 : Solver
    {
        private string _seed;
        private int _start;
        private int _length;
        private long _offsetStar2 = 100000000000000;
        public SolverDay8(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            _seed = fileReader.Read().Split(':')[1].Trim();
            _start = int.Parse(fileReader.Read().Split(':')[1].Trim());
            _length = int.Parse(fileReader.Read().Split(':')[1].Trim());
            fileReader.Close();
        }

        private void BuildSeed(int step, StringBuilder seed)
        {
            string substring = seed.ToString().Substring(step - 1, step);
            seed.Append(substring.Reverse().ToArray());
            if (seed.Length < _start + _length)
            {
                BuildSeed(++step, seed);
            }
        }
        public override string GetSolution1Star()
        {
            StringBuilder str = new StringBuilder(_seed);
            BuildSeed(1,  str);
            return str.ToString().Substring(_start-1, _length);
        }
    }
}
