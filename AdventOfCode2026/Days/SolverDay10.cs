using System;
using System.Collections.Generic;
using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Datas;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay10 : Solver
    {
        private List<UndirectedGraph<Coord2D<int>>> _graphs;
        private List<List<string>> _maps;
        public SolverDay10(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _maps = new();
            _graphs = new();
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            while (!fileReader.EndOfStream)
            {
                List<string> oneMap = new();  
                var s = fileReader.Read();
                while (!string.IsNullOrEmpty(s))
                {
                    oneMap.Add(s);
                    s = fileReader.Read();
                }
                _maps.Add(oneMap);
            }
            fileReader.Close();
            foreach (var map in _maps)
            {
                UndirectedGraph<Coord2D<int>> graph = new UndirectedGraph<Coord2D<int>>();
           
                for (int i=1;i<map.Count-1;i++)
                {
                    for (int j = 1; j < map[i].Length-1;j++)
                    {
                        var coord = new Coord2D<int>(i, j);
                        graph.AddNode(coord);
                        if (map[i-1][j]!='#')
                        {
                            graph.AddEdge(coord, new Coord2D<int>(i - 1, j));
                        }
                        if (map[i][j - 1] != '#')
                        {
                            graph.AddEdge(coord, new Coord2D<int>(i, j - 1));
                        }
                    }
                }
                _graphs.Add(graph);
            }
        }
        public override string GetSolution1Star()
        {
            long solution = 1;
            foreach (var map in _maps)
            {
                int nbGraph = _maps.IndexOf(map);
                if (_verbose) Console.WriteLine("New Region");
                long regionInstCount = 0;
                int startInd = 0;
                int endInd = 0;
                int nbRegion = map[1].Count(x => x == '@');
                for (int i = 0; i < nbRegion; i++)
                {
                    startInd = map[1].IndexOf('@', startInd);
                    endInd = map[map.Count - 2].IndexOf('S', endInd);
                    var inst = _graphs[nbGraph].ShortestPathBFS(new Coord2D<int>(1, startInd), new Coord2D<int>(map.Count - 2, endInd));
                    regionInstCount += inst;
                    startInd++;
                    endInd++;
                    if (_verbose) Console.WriteLine($"Zone {i} : {regionInstCount}");
                }
                solution *= regionInstCount;
                
            }
            return solution.ToString();
        }
    }
}
