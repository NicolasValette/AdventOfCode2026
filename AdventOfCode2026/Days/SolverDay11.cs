using AdventOfCode2026.Days.Day11;
using AdventOfCode2026.Days.Day5;
using Toolbox.AdventOfCode;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay11 : Solver
    {
        private List<ProgramInstruction> _instructions;
        public SolverDay11(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _instructions = new List<ProgramInstruction>();
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            while (!fileReader.EndOfStream)
            {
                string line = fileReader.Read();
                string inst = line.Split('=')[1].Trim();
                var tokens = inst.Split(' ');

                ProgramInstruction instruction;
                if (tokens[0] == "acc") // Add instruction
                {
                    if (tokens.Length >= 4) // IF instruction
                    {
                        if (tokens[5] == ">")
                        {
                            instruction = new AdditionInstruction(long.Parse(tokens[2]), x => x > long.Parse(tokens[6]));
                        }
                        else
                        {
                            instruction = new AdditionInstruction(long.Parse(tokens[2]), x => x < long.Parse(tokens[6]));
                        }
                    }
                    else
                        instruction = new AdditionInstruction(long.Parse(tokens[2]));
                }
                else // Substract Instruction
                {
                    if (tokens.Length >= 4) // IF instruction
                    {
                        if (tokens[5] == ">")
                        {
                            instruction = new SubstractionInstruction(long.Parse(tokens[0]), x => x > long.Parse(tokens[6]));
                        }
                        else
                        {
                            instruction = new SubstractionInstruction(long.Parse(tokens[0]), x => x < long.Parse(tokens[6]));
                        }
                    }
                    else
                        instruction = new SubstractionInstruction(long.Parse(tokens[0]));
                }
                _instructions.Add(instruction);
            }
            fileReader.Close();
        }
        private long RunProgram (int accumulator)
        {
            long acc = accumulator;
            foreach (var instruction in _instructions)
            {
                acc = instruction.ExecuteInstruction(acc);
            }
            return acc;
        }

        public override string GetSolution1Star()
        {
            return RunProgram(2026).ToString();
        }
        public override string GetSolution2Star()
        {
           
            return base.GetSolution2Star();
        }
    }
}
