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
            foreach (var a in _trees)
            {
                var possibleTrees = _trees.Where(t => t != a && t.X > a.X || t.Y > a.Y).ToList();
                foreach (var c in possibleTrees)
                {
                    //longueur de la diagonale
                    var dist = Coord2D<int>.Distance(a, c);
                    //b
                    new Coord2D<int>(((a.X + c.X) / 2) - ((a.Y - c.Y) / 2), 2);


                }
            }
            return solution;
        }
        public long GetSolution2Starold()
        {
            long solution = 0;
            foreach (var tree in _trees)
            {
                var possibleTrees = _trees.Where(t => t != tree && t.X > tree.X || t.Y > tree.Y).ToList();
                foreach (var possibleTree in possibleTrees)
                {

                    var dist = Coord2D<int>.Distance(tree, possibleTree);

                    //var listTrees = _trees.Where((t => Coord2D<int>.Distance(tree, t) == dist || Coord2D<int>.Distance(possibleTree, t) == dist)).ToList();
                    var thirdTree = _trees.FirstOrDefault((t => (Coord2D<int>.Distance(tree, t) == dist || Coord2D<int>.Distance(possibleTree, t) == dist)
                                                                && t.X > tree.X && t.Y > tree.Y
                                                                && t != tree && t != possibleTree));
                    if (thirdTree is not null)
                    {
                        Coord2D<int> fourthTree = new Coord2D<int>(tree.X + thirdTree.X - possibleTree.X, tree.Y + thirdTree.Y - possibleTree.Y);
                        Coord2D<int> fourthTree2 = new Coord2D<int>(thirdTree.X + possibleTree.X - tree.X, thirdTree.Y + possibleTree.Y - tree.Y);
                        if (_trees.Contains(fourthTree) && Coord2D<int>.Distance(tree, thirdTree) == Coord2D<int>.Distance(possibleTree, fourthTree))
                        {
                            Console.WriteLine($"Trees : {tree} - {possibleTree} - {thirdTree} - {fourthTree} ");
                            solution++;
                        }
                    }

                }
            }
            return solution;
        }
    }
}
