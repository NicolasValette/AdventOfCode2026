using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Utilities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode2026.Days
{
    internal class SolverDay8 : Solver
    {
        private string _seed;
        private int _start;
        private int _length;
        private long _offsetStart2 = 100_000_000_000_000;
        public SolverDay8(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _seed = string.Empty;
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


        private long FindStep(long targetPos, int baseLength)
        {
            if (targetPos <= baseLength)
                return 0;

            long delta = targetPos - baseLength;
            double estimate = (-1.0 + Math.Sqrt(1.0 + 8.0 * delta)) / 2.0;
            long k = (long)Math.Ceiling(estimate);

            while ((k * (k + 1)) / 2 < delta)
            {
                k++;
            }

            while (k > 1 && (((k - 1) * k) / 2) >= delta)
            {
                k--;
            }

            return k;
        }

        private int RewindPos(long pos)
        {
            int baseLength = _seed.Length;
            long kMax = FindStep(pos, baseLength);

            for (long k = kMax; k >= 1; k--)
            {
                long l = baseLength + ((k - 1) * k) / 2;
                if (pos > l)
                {
                    long j = pos - l;
                    pos = 2 * k - j;
                }
            }

            return (int)pos;
        }


        private string FindPass()
        {
            var result = new StringBuilder(_length);
            long startPos = _start + _offsetStart2;

            for (int i = 0; i < _length; i++)
            {
                long posCible = startPos + i;
                int posBase = RewindPos(posCible);
                result.Append(_seed[posBase - 1]);
            }

            return result.ToString();
        }
            

        public override string GetSolution1Star()
        {
            StringBuilder str = new StringBuilder(_seed);
            BuildSeed(1,  str);
            return str.ToString().Substring(_start - 1, _length);
        }
        public override string GetSolution2Star()
        {
            return FindPass();
        }
            
    }
}
