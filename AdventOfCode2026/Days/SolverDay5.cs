using AdventOfCode2026.Days.Day5;
using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay5 : Solver
    {
        List<Instruction> _instructions = new List<Instruction>();
        public SolverDay5(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            while (!fileReader.EndOfStream)
            {
                char c = fileReader.ReadChar();
                if (c != '[')
                    continue;

                // New instruction block
                while (c != ']')
                {
                    Instruction inst = null;
                    c = fileReader.ReadChar();
                    if (c == ']')
                        break;
                    //Mult instruction
                    if (c == '*')
                    {
                        c = fileReader.ReadChar();
                        inst = new OperationInstruction(OperationType.MULT, long.Parse(c.ToString()));
                        
                    }
                    //Div instruction
                    else if (c == '/')
                    {
                        c = fileReader.ReadChar();
                        inst = new OperationInstruction(OperationType.DIV, long.Parse(c.ToString()));
                    }
                    //Oct instruction
                    else if (c == 'o')
                    {
                        inst = new OctoInstruction();
                    }
                    //Append or Replace instruction
                    else if (char.IsDigit(c))
                    {
                        int firstValue = int.Parse(c.ToString());
                        c = fileReader.ReadChar();
                        //Append instruction
                        if (c == ']')
                        {
                            inst = new AppendInstruction(firstValue);
                        }
                        //Replace instruction
                        else
                        {
                            fileReader.ReadChar(); // Read the >
                            c = fileReader.ReadChar();
                            int secondValue = int.Parse(c.ToString());
                            inst = new ReplaceInstruction(firstValue, secondValue);
                        }
                    }
                    //Backspace instruction
                    else
                    {
                        inst = new BackSpaceInstruction();
                    }
                    _instructions.Add(inst);
                    // Skip to the end of the instruction block
                    while (c != ']')
                    {
                        c = fileReader.ReadChar();
                    }
                }
            }
            fileReader.Close();
        }
        public override string GetSolution1Star()
        {
            HashSet<long> results = new HashSet<long>();
            for (int i = 0; i < _instructions.Count; i++)
            {
                long value = 0;
                StringBuilder strb = new StringBuilder();
                strb.Append(_instructions[i].ToString());
                value = _instructions[i].Execute(value);
                for (int j = 0; j < _instructions.Count; j++)
                {
                    long value2 = value;
                    strb.Append(_instructions[j].ToString());
                    value2 = _instructions[j].Execute(value2);
                    for (int k = 0; k < _instructions.Count; k++)
                    {
                        long value3 = value2;
                        strb.Append(_instructions[k].ToString());
                        value3 = _instructions[k].Execute(value3);
                        if (results.Add(value3) && _verbose)
                            Console.WriteLine($"{value3}: {_instructions[i]}{_instructions[j]}{_instructions[k]}");
                    }
                }
            }
            
            return results.Sum().ToString();
        }
        private void PushButton(long value, ref HashSet<long> memset)
        {

            for (int i = 0; i < _instructions.Count; i++)
            {
                long newvalue = _instructions[i].Execute(value);
                if (newvalue > 9999)
                    continue;

                if (memset.Add(newvalue))
                    PushButton(newvalue, ref memset);
            }
        }
        public override string GetSolution2Star()
        {
            HashSet<long> memset = new();
            PushButton(0, ref memset);
            return memset.Sum().ToString();
        }
    }
}
