using Toolbox.AdventOfCode;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay4 : Solver
    {
        List<string> _values = new List<string>();
        public SolverDay4(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            while (!fileReader.EndOfStream)
            {
                string line = fileReader.Read();
                
                //string l =string.Concat(line, line);
                
                _values.Add(line);
            }
            fileReader.Close();
        }
        private int FindPattern(string input, int patternLength)
        {
            char[] instructions = new string('?', patternLength).ToArray();
            for (int i = 0;i<input.Length;i++)
            {
                if (input[i] == '?')
                {
                    continue;
                }

                if (instructions[i%patternLength] == '?')
                {
                    instructions[i%patternLength] = input[i];
                }
                else if (instructions[i % patternLength] != input[i])
                {
                    return -1;
                }
            }
            if (_verbose)
                Console.WriteLine($"Pattern found for {input} : {new string(instructions)}");
            return instructions.Length;
        }
        public override string GetSolution1Star()
        {
            long solution = 0;
            foreach (string value in _values)
            {
                for (int patternLength = 1; patternLength <= value.Length; patternLength++)
                {
                    int length = FindPattern(value, patternLength);
                    if (length != -1)
                    {
                        solution+=length;
                        break;
                    }
                }
            }
            return solution.ToString();
        }
        public override string GetSolution2Star()
        {
            long solution = 0;
            var str = string.Join("", _values);
            
            for (int patternLength = 1; patternLength <= str.Length; patternLength++)
            {
                int length = FindPattern(str, patternLength);
                if (length != -1)
                {
                    return length.ToString();
                }
            }
            return base.GetSolution2Star();
        }
    }
}
