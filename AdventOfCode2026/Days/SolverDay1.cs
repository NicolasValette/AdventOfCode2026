using System;
using System.Collections.Generic;
using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay1 : Solver
    {
        private List<string> _values = new List<string>();
        public SolverDay1(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            //TODO: Modif inputPath in toolbox
            FileReader fileReader = new FileReader(path, inputFile);
            _values = fileReader.ReadAndSplitInto2DList();
            fileReader.Close();
        }

        public override long GetSolution1Star()
        {
            long sol, max1, max2, max3 = 0;
            int[] count = new int[1000];
            _values.ForEach(x => count[int.Parse(x)]++);
            max1 = count.IndexOf(count.Max());
            count[max1] = 0;

            max2 = count.IndexOf(count.Max());
            count[max2] = 0;

            max3 = count.IndexOf(count.Max());
            count[max3] = 0;
            sol = max1 * max2 * max3;
            Console.WriteLine($"Max1 : {max1} Max2 : {max2} Max3 : {max3}");
            return sol;
        }
        public override long GetSolution2Star()
        {
            long sol, min1, min2, min3 = 0;
            int[] count = new int[1000];
            _values.ForEach(x => count[int.Parse(x)]++);
            min1 = count.IndexOf(count.Where(x=> x >0).Min());
            count[min1] = 0;
            min2 = count.IndexOf(count.Where(x => x > 0).Min());
            count[min2] = 0;
            min3 = count.IndexOf(count.Where(x => x > 0).Min());
            count[min3] = 0;
            sol = min1 * min2 * min3;

            Console.WriteLine($"Min1 : {min1} Min2 : {min2} Min3 : {min3}");
            return sol;
        }
    }

}
