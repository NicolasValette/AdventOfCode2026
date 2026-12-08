using AdventOfCode2026.Days.Day2;
using Toolbox.AdventOfCode;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay2 : Solver
    {
        string _values = string.Empty;
        public SolverDay2(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            _values = fileReader.ReadToEnd();
            fileReader.Close();
        }

        public override string GetSolution1Star()
        {
            long sol = 0;
            int currentPosition = 0;
            Waypoints waypoints = new Waypoints(0);
            while (currentPosition < _values.Length)
            {
                sol += waypoints.GoNextPosition(_values[currentPosition]);
                currentPosition++;
            }
            return sol.ToString();
        }

        public override string GetSolution2Star()
        {
            Waypoints waypoints = new Waypoints(0);
            return waypoints.RearrangeDistance(_values).ToString();
        }
    }
}
