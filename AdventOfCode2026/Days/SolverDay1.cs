using System;
using System.Collections.Generic;
using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay1 : Solver
    {
        public SolverDay1(string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            ReadInputFile();
        }
        public void ReadInputFile()
        {
            //TODO: Modif inputPath in toolbox
            FileReader fileReader = new FileReader("TestInput.txt");
            //FileReader fileReader = new FileReader("InputDay1.txt");
            fileReader.Close();
        }
    }
}
