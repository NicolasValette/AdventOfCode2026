using AdventOfCode2026.Days.Day5;
using AdventOfCode2026.Days.Day7;
using System.Globalization;
using Toolbox.AdventOfCode;
using Toolbox.Datas;
using Toolbox.Utilities;
using LinearEquation = AdventOfCode2026.Days.Day7.LinearEquation;


namespace AdventOfCode2026.Days
{
    internal class SolverDay7 : Solver
    {
        private Dictionary<string, PositionInstruction> _instructions;
        private List<PositionInstruction> _instructionsList;
        private string _relativeFromX;
        public SolverDay7(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            _instructions = new Dictionary<string, PositionInstruction>();
            _instructionsList = new List<PositionInstruction>();
            ReadInputFile(path, inputFile);
            _relativeFromX = string.Empty;
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            while (!fileReader.EndOfStream)
            {
                var line = fileReader.Read();
                var str = line.Split("is");

                // the line describe a position
                if (str[1].Trim().StartsWith("at"))
                {
                    var coorstr = str[1].Substring(3).Split(',');
                    var pos = new PositionValue(str[0].Trim(), int.Parse(coorstr[0].Trim()), int.Parse(coorstr[1].Trim()));
                    _instructions[str[0].Trim()] =  pos;
                    _instructionsList.Add(pos);
                }
                //the line describe between position
                else if (str[1].Trim().StartsWith("between"))
                {
                    var between = str[1].Substring(8).Split("and");
                    var bet = new BetweenPosition(str[0].Trim(), between[0].Trim(), between[1].Trim());
                    _instructions.TryAdd(str[0].Trim(), bet);
                    _instructionsList.Add(bet);
                }
                //the line describe relative position
                else
                {
                    var relative = str[1].Split("from");
                    var relativeLabel = relative[1].Trim();
                    var value = relative[0].Trim().Split(',');

                    int asign = value[0][0] == '-' ? -1 : 1;
                    int valueA = int.Parse(value[0].Trim().Substring(1)) * asign;

                    int bsign = value[1][0] == '-' ? -1 : 1;
                    int valueB = int.Parse(value[1].Trim().Substring(1)) * bsign;
                    var rel = new RelativePosition(str[0].Trim(), relativeLabel.Trim(), valueA, valueB);
                    _instructions.TryAdd(str[0].Trim(), rel);
                    _instructionsList.Add(rel);
                    
                    if (relativeLabel.Trim() =="X")
                    {
                        _relativeFromX = str[0].Trim();
                    }
                }
            }
            fileReader.Close();
        }
        public Coord2D<int> FindCoord(string label)
        {
            if (_instructions.TryGetValue(label, out var instruction))
            {
                if (instruction is PositionValue posValue)
                {
                    return posValue.Coord;
                }
                else if (instruction is BetweenPosition betValue)
                {
                    Coord2D<int> coord1 = FindCoord(betValue.FirstLabel);
                    Coord2D<int> coord2 = FindCoord(betValue.SecondLabel);
                    Coord2D<int> coord = new Coord2D<int>(coord1.X +((coord2.X - coord1.X)/2), coord1.Y + ((coord2.Y - coord1.Y) / 2));
                    _instructions.Remove(betValue.Label);
                    _instructions.Add(betValue.Label, new PositionValue(betValue.Label, coord.X, coord.Y));
                    return coord;
                }
                else if (instruction is RelativePosition relValue)
                {
                    Coord2D<int> relCoord = FindCoord(relValue.RelativeLabel);
                    Coord2D<int> coord = new Coord2D<int>(relCoord.X + relValue.Xoffset, relCoord.Y + relValue.Yoffset);
                    _instructions.Remove(relValue.Label);
                    _instructions.Add(relValue.Label, new PositionValue(relValue.Label, coord.X, coord.Y));
                    return coord;
                }
            }
            throw new Exception("Invalid element in instruction Dictionnary");
        }
        public override long GetSolution1Star()
        {
            Console.WriteLine(FindCoord("SHOVEL"));
            return base.GetSolution1Star();
        }
        public override long GetSolution2Star()
        {
            // Tu utilises EXACTEMENT ta classe EquationSystemBuilder
            var builder = new EquationSystemBuilder();

            List<LinearEquation> equationsX = builder.BuildEquations(_instructionsList, Axis.X);
            List<LinearEquation> equationsY = builder.BuildEquations(_instructionsList, Axis.Y);

            Rational[,] matrixX = builder.ToAugmentedMatrix(equationsX);
            Rational[,] matrixY = builder.ToAugmentedMatrix(equationsY);


            if (!builder.TryGetVariableIndex("X", out int colX))
                throw new InvalidOperationException("Le point 'X' n'apparaît dans aucune instruction.");



            // 3. Résout uniquement la colonne correspondant à "X"
            Rational exactX = MatrixSolver.SolveForColumn(matrixX, builder.VariableCount, colX);
            Rational exactY = MatrixSolver.SolveForColumn(matrixY, builder.VariableCount, colX);

            // 4. Convertit en coordonnées entières
            long finalX = exactX.ToInt64Exact();
            long finalY = exactY.ToInt64Exact();

            Console.WriteLine($"Coordonnée de X : ({finalX}, {finalY})");

            return base.GetSolution2Star();
        }
    }
}
