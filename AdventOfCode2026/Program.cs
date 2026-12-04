using Toolbox.AdventOfCode;
using System.Diagnostics;
using AdventOfCode2026.Days;

namespace AdventOfCode2025
{
    internal class Program
    {
        private const string INPUTPATH = "E:\\Dev\\git\\Source\\Repos\\AdventOfCode2026\\AdventOfCode2026\\Ressources\\Input\\";

        static void Main(string[] args)
        {
        Solver day;
            if (args.Length == 0)
            {
                day = new SolverDay4(INPUTPATH, "InputDay4.txt", false);
            }
            else
            {
                day = new SolverDay4(INPUTPATH);
            }
            Stopwatch sw = new Stopwatch();

            #region Solution 1 étoile
            Console.WriteLine("###" + day.GetType().Name + "###");
            Console.WriteLine("####################");
            Console.WriteLine("Resolution 1 étoiles");
            sw.Start();
            long solution = day.GetSolution1Star();
            sw.Stop();

            Console.WriteLine("solution : " + solution);
            Console.WriteLine("RunTime :" + sw.Elapsed);
            Console.WriteLine("####################");
            Console.WriteLine("");
            #endregion

            sw.Reset();

            #region Solution 2 étoiles
            Console.WriteLine("####################");
            Console.WriteLine("Resolution 2 étoiles");
            sw.Start();
            long solution2 = day.GetSolution2Star();
            sw.Stop();

            Console.WriteLine("solution : " + solution2);
            Console.WriteLine("RunTime :" + sw.Elapsed);
            Console.WriteLine("####################");
            Console.WriteLine("");
            #endregion
        }
    }
}