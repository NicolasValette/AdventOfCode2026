using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Toolbox.AdventOfCode;
using Toolbox.Datas;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay6 : Solver
    {
        UndirectedGraph<int> _grid;
        (int X, int Y) pointA = (47, 30);
        (int X, int Y) pointB = (29, 59);
        (int X, int Y) pointC = (56, 35);
        //(int X, int Y) pointA = (11,20);
        //(int X, int Y) pointB = (10,22);
        //(int X, int Y) pointC = (12,20);
        public SolverDay6(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _grid = new UndirectedGraph<int>();
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            while (!fileReader.EndOfStream)
            {
                var line = fileReader.Read();
                var str = line.Split('-');
                var nodes = str[1].Split(',');
                foreach (var item in nodes)
                {
                    _grid.AddEdge(int.Parse(str[0]), int.Parse(item));
                }
            }
            fileReader.Close();
        }
        private int FindCenter()
        {
            var perim = _grid.Nodes.Where(x => _grid.GetNeighbours(x.Value).Count <= 3).ToList().Count;
            var sideLength = perim / 4;
            var corners = _grid.Nodes.Where(x => _grid.GetNeighbours(x.Value).Count == 2).ToList();
            var listCorners0 = _grid.GetNeighbourAdDist(corners[0].Value, sideLength);
            var listCorners1 = _grid.GetNeighbourAdDist(corners[1].Value, sideLength);
            var listCorners2 = _grid.GetNeighbourAdDist(corners[2].Value, sideLength);
            var listCorners3 = _grid.GetNeighbourAdDist(corners[3].Value, sideLength);
            foreach (var node in listCorners0)
            {
                if (listCorners1.Contains(node) && listCorners2.Contains(node) && listCorners3.Contains(node))
                {
                    return node;
                }
            }
            return -1;
        }
        public override long GetSolution1Star()
        {
            int center = FindCenter();

            return center;
        }
        public List<(int x, int y)> FindCoordinate(int point, int gridSize)
        {
            var dist = _grid.ShortestPathBFS(1, point);
            var dist2 = _grid.ShortestPathBFS(2, point);
            var dist3 = _grid.ShortestPathBFS(3, point);
            int deg1 = _grid.GetNeighbours(1).Count;
            int deg2 = _grid.GetNeighbours(1).Count;
            int deg3 = _grid.GetNeighbours(1).Count;

            int minX = Math.Min(pointA.X, Math.Min(pointB.X, pointC.X)) - gridSize;
            int minY = Math.Min(pointA.Y, Math.Min(pointB.Y, pointC.Y)) - gridSize;
            int maxX = Math.Max(pointA.X, Math.Max(pointB.X, pointC.X)) + gridSize;
            int maxY = Math.Max(pointA.Y, Math.Max(pointB.Y, pointC.Y)) + gridSize;
            var candidates = new List<(int x, int y)>();
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (Math.Abs(x - pointA.X) + Math.Abs(y - pointA.Y) == dist &&
                        Math.Abs(x - pointB.X) + Math.Abs(y - pointB.Y) == dist2 &&
                        Math.Abs(x - pointC.X) + Math.Abs(y - pointC.Y) == dist3)
                    {
                        candidates.Add((x, y));
                    }
                }
            }
            return candidates;
        }
        public override long GetSolution2Star()
        {
            var perim = _grid.Nodes.Count(x => _grid.GetNeighbours(x.Value).Count <= 3);
            int sideLength = perim / 4; // 40 ici
            var corners = _grid.Nodes.Where(x => _grid.GetNeighbours(x.Value).Count == 2).ToList();

            int corner1 = corners[0].Value;
            int oppositeCorner = 0;
            var adjacentCorners = new List<int>();

            // On cherche deux coins opposés
            for (int i = 1; i < corners.Count; i++)
            {
                int d = (int)_grid.ShortestPathBFS(corner1, corners[i].Value);
                if (d == sideLength * 2)
                    oppositeCorner = corners[i].Value;
                else
                    adjacentCorners.Add(corners[i].Value);
            }

            int adj1 = adjacentCorners[0];
            int adj2 = adjacentCorners[1];

            // On cherche les coordonnées possibles pour les coins
            var candCorner = FindCoordinate(corner1, sideLength);
            var candOpposite = FindCoordinate(oppositeCorner, sideLength);

            int distA =(int)_grid.ShortestPathBFS(1, 2026);
            int distB =(int)_grid.ShortestPathBFS(2, 2026);
            int distC =(int)_grid.ShortestPathBFS(3, 2026);

            int d1_c1 =(int)_grid.ShortestPathBFS(1, corner1);
            int d2_c1 =(int)_grid.ShortestPathBFS(2, corner1);
            int d3_c1 =(int)_grid.ShortestPathBFS(3, corner1);

            int d1_opp = (int)_grid.ShortestPathBFS(1, oppositeCorner);
            int d2_opp = (int)_grid.ShortestPathBFS(2, oppositeCorner);
            int d3_opp = (int)_grid.ShortestPathBFS(3, oppositeCorner);

            int d1_a1 = (int)_grid.ShortestPathBFS(1, adj1);
            int d2_a1 = (int)_grid.ShortestPathBFS(2, adj1);
            int d3_a1 = (int)_grid.ShortestPathBFS(3, adj1);
                
            int d1_a2 = (int)_grid.ShortestPathBFS(1, adj2);
            int d2_a2 = (int)_grid.ShortestPathBFS(2, adj2);
            int d3_a2 = (int)_grid.ShortestPathBFS(3, adj2);

            bool MatchesPoint(int x, int y, int d1, int d2, int d3) =>
                Math.Abs(x - pointA.X) + Math.Abs(y - pointA.Y) == d1 &&
                Math.Abs(x - pointB.X) + Math.Abs(y - pointB.Y) == d2 &&
                Math.Abs(x - pointC.X) + Math.Abs(y - pointC.Y) == d3;

            foreach (var a in candCorner)
            {
                if (!MatchesPoint(a.x, a.y, d1_c1, d2_c1, d3_c1))
                    continue;

                foreach (var b in candOpposite)
                {
                    if (Math.Abs(a.x - b.x) != sideLength || Math.Abs(a.y - b.y) != sideLength)
                        continue;

                    if (!MatchesPoint(b.x, b.y, d1_opp, d2_opp, d3_opp))
                        continue;

                    var c = (x: a.x, y: b.y);
                    var d = (x: b.x, y: a.y);

                    // Deux assignations possibles pour (adj1, adj2) vers (c, d)
                    bool case1 = MatchesPoint(c.x, c.y, d1_a1, d2_a1, d3_a1) &&
                                 MatchesPoint(d.x, d.y, d1_a2, d2_a2, d3_a2);

                    bool case2 = MatchesPoint(c.x, c.y, d1_a2, d2_a2, d3_a2) &&
                                 MatchesPoint(d.x, d.y, d1_a1, d2_a1, d3_a1);

                    if (!case1 && !case2)
                        continue;

                    int nodeForC = case1 ? adj1 : adj2;
                    int nodeForD = case1 ? adj2 : adj1;

                    int minX = Math.Min(a.x, b.x);
                    int maxX = Math.Max(a.x, b.x);
                    int minY = Math.Min(a.y, b.y);
                    int maxY = Math.Max(a.y, b.y);

                    int d2026_a = (int)_grid.ShortestPathBFS(corner1, 2026);
                    int d2026_b = (int)_grid.ShortestPathBFS(oppositeCorner, 2026);
                    int d2026_c = (int)_grid.ShortestPathBFS(nodeForC, 2026);
                    int d2026_d = (int)_grid.ShortestPathBFS(nodeForD, 2026);

                    for (int x = minX; x <= maxX; x++)
                    {
                        for (int y = minY; y <= maxY; y++)
                        {
                            bool ok3 = Math.Abs(x - pointA.X) + Math.Abs(y - pointA.Y) == distA &&
                                       Math.Abs(x - pointB.X) + Math.Abs(y - pointB.Y) == distB &&
                                       Math.Abs(x - pointC.X) + Math.Abs(y - pointC.Y) == distC;

                            bool ok4 = Math.Abs(x - a.x) + Math.Abs(y - a.y) == d2026_a &&
                                       Math.Abs(x - b.x) + Math.Abs(y - b.y) == d2026_b &&
                                       Math.Abs(x - c.x) + Math.Abs(y - c.y) == d2026_c &&
                                       Math.Abs(x - d.x) + Math.Abs(y - d.y) == d2026_d;

                            if (ok3 && ok4)
                            {
                                Console.WriteLine($"2026 : ({x},{y})");
                            }
                        }
                    }
                }
            }

            return base.GetSolution2Star();
        }
    }
}
