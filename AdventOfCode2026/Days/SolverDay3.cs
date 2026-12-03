using System;
using System.Collections.Generic;
using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Datas;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay3 : Solver
    {
        List<Coord2D<int>> _trees = new List<Coord2D<int>>();
        public SolverDay3(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            int i=0, j=0;
            while (!fileReader.EndOfStream)
            {
                var c = fileReader.ReadChar();
                if (c == '#')
                {
                    _trees.Add(new Coord2D<int>(i, j));
                    i++;
                }
                else if (c == '.')
                {
                    i++;
                }
                else if (c == '\n')
                {
                    i = 0;
                    j++;
                }        
            }
            fileReader.Close();
        }
        public override long GetSolution1Star()
        {
            long solution = 0;
            foreach (var tree in _trees)
            {
                var possibleTrees = _trees.Where(t => t != tree && t.X > tree.X && t.Y > tree.Y).ToList();
                foreach (var possibleTree in possibleTrees)
                {
                    var dist = possibleTree.X - tree.X;
                    if (dist == possibleTree.Y - tree.Y)
                    {
                        if (_trees.Contains(new Coord2D<int>(tree.X, possibleTree.Y)) && _trees.Contains(new Coord2D<int>(possibleTree.X, tree.Y)))
                        {
                            solution++;
                        }
                    }
                }
            }
            return solution;
        }
        public override long GetSolution2Star()
        {
            long solution = 0;
            List <(Coord2D<int>, Coord2D<int>)> _diagList = new();
            foreach (var a in _trees)
            {
                var possibleTrees = _trees.Where(t => t != a && t.X >= a.X && t.Y >= a.Y).ToList();
                foreach (var c in possibleTrees)
                {
                    //longueur de la diagonale
                    var dist = Coord2D<int>.Distance(a, c);
                    //b
                    var b = new Coord2D<int>((int)Math.Round(((a.X + c.X) / 2f) - ((a.Y - c.Y) / 2f)), (int)Math.Round(((a.Y + c.Y) / 2f) + ((a.X - c.X) / 2f)));
                    var bf = new Coord2D<float>(((a.X + c.X) / 2f) - ((a.Y - c.Y) / 2f), ((a.Y + c.Y) / 2f) + ((a.X - c.X) / 2f));
                    
                    //d
                    var d = new Coord2D<int>((int)Math.Round(((a.X + c.X) / 2f) + ((a.Y - c.Y) / 2f)), (int)Math.Round(((a.Y + c.Y) / 2f) - ((a.X - c.X) / 2f)));
                    var df = new Coord2D<float>(((a.X + c.X) / 2f) + ((a.Y - c.Y) / 2f), ((a.Y + c.Y) / 2f) - ((a.X - c.X) / 2f));
                    if (float.IsInteger(bf.X) && float.IsInteger(bf.Y) && float.IsInteger(df.X) && float.IsInteger(df.Y) && _trees.Contains(b) && _trees.Contains(d))
                    {
                        if (_diagList.Contains((a, c)) || _diagList.Contains((c, a))|| _diagList.Contains((b,d)) || _diagList.Contains((d,b)))
                        {
                            continue;
                        }
                        _diagList.Add((a, c));
                        _diagList.Add((c, a));
                        _diagList.Add((b, d));
                        _diagList.Add((d, b));
                        solution++;
                    }
                }
            }
            return solution;
        }
    }
}
