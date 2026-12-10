using AdventOfCode2026.Days.Day9;
using Toolbox.AdventOfCode;
using Toolbox.Datas;
using Toolbox.Utilities;

namespace AdventOfCode2026.Days
{
    internal class SolverDay9 : Solver
    {
        char[][] _map;
        private UndirectedGraph<Trace> _graph;
        public SolverDay9(string path, string inputFile = "TestInput.txt", bool verbose = true)
        {
            _graph = new UndirectedGraph<Trace>();
            _verbose = verbose;
            ReadInputFile(path, inputFile);
        }
        public void ReadInputFile(string path, string inputFile)
        {
            FileReader fileReader = new FileReader(path, inputFile);
            _map = fileReader.ReadToEndAndSplitInto2DCharArray();
            fileReader.Close();
        }

        private void BuildGraph()
        {
            for (int i = 0; i < _map.Length; i++)
            {
                for (int j = 0; j < _map[i].Length; j++)
                {
                    if (_map[i][j] == '#') continue;
                    Trace t = new Trace(string.Concat(i, j));
                    t.I = i;
                    t.J = j;
                    _graph.AddNode(t);
                }
            }
            for (int i = 0; i < _map.Length; i++)
            {
                for (int j = 0; j < _map[i].Length; j++)
                {

                    Trace t = _graph.GetNode(string.Concat(i, j));
                    if (i-1 >=0 &&((_map[i][j] == 'L' || _map[i][j] == 'J'|| _map[i][j] =='.' || _map[i][j] == '|')) && (_map[i - 1][j]=='F'|| _map[i - 1][j] =='7'|| _map[i - 1][j] =='|'||_map[i - 1][j] =='.'))
                    {
                        t.North = true;
                        var northT = _graph.GetNode(string.Concat(i - 1, j));
                        if (northT != null)
                        {
                            _graph.AddEdge(t, northT);
                        }
                    }

                    if (i + 1 < _map.Length && ((_map[i][j] == 'F' || _map[i][j] == '7' || _map[i][j] == '.' || _map[i][j] == '|')) && (_map[i + 1][j] == 'L' || _map[i + 1][j] == 'J' || _map[i + 1][j] == '|' || _map[i + 1][j] == '.'))
                    {
                        t.South = true;
                        var southT = _graph.GetNode(string.Concat(i + 1, j));
                        if (southT!=null)
                            _graph.AddEdge(t, southT);
                    }

                    if (j - 1 >=0 && ((_map[i][j] == '7' || _map[i][j] == 'J' || _map[i][j] == '.'|| _map[i][j] == '-')) && (_map[i][j-1] == 'L' || _map[i][j-1] == 'F' || _map[i][j-1] == '-' || _map[i][j-1] == '.'))
                    {
                        t.West = true;
                        var westT = _graph.GetNode(string.Concat(i, j-1));
                        if (westT != null)
                            _graph.AddEdge(t, westT);
                    }

                    if (j + 1 < _map[i].Length && ((_map[i][j] == 'L' || _map[i][j] == 'F' || _map[i][j] == '.' || _map[i][j] == '-')) && (_map[i][j + 1] == '7' || _map[i][j + 1] == 'J' || _map[i][j + 1] == '-' || _map[i][j + 1] == '.'))
                    {
                        t.East = true;
                        var eastT = _graph.GetNode(string.Concat(i, j - 1));
                        if (eastT != null)
                            _graph.AddEdge(t, eastT);
                    }
                }

            }
        }
        private void ShotRay(Directions from, int i, int j)
        {
            bool northIsClose, southIsClose, westIsClose, eastIsClose;
            bool fromNorth, fromSouth, fromWest, fromEast;
            
            northIsClose = i - 1 < 0 || _map[i - 1][j] == '#' || _map[i - 1][j] == 'L' || _map[i - 1][j] == 'J';
            fromNorth = i - 1 >= 0 && (_map[i - 1][j] == 'F' || _map[i - 1][j] == '7' || _map[i - 1][j] == '|');

            southIsClose = i + 1 >= _map.Length || _map[i + 1][j] == '#' || _map[i + 1][j] == '7' || _map[i + 1][j] == 'F';
            fromSouth = i + 1 < _map.Length && (_map[i + 1][j] == 'L' || _map[i + 1][j] == 'J' || _map[i + 1][j] == '|');

            westIsClose = j - 1 < 0 || _map[i][j - 1] == '#' || _map[i][j - 1] == '7' || _map[i][j - 1] == 'J';
            fromWest = j - 1 >= 0 && (_map[i][j - 1] == 'F' || _map[i][j - 1] == 'L' || _map[i][j - 1] == '-');

            eastIsClose = j + 1 >= _map[i].Length || _map[i][j + 1] == '#' || _map[i][j + 1] == 'F' || _map[i][j + 1] == 'L';
            fromEast = j + 1 < _map[i].Length && (_map[i][j + 1] == 'J' || _map[i][j + 1] == '7' || _map[i][j + 1] == '-');

        }

        private void PutCorner()
        {
            int maxi = _map.Length;
            int maxj = _map[0].Length;
            if (_map[0][0] == '.')
                _map[0][0] = 'F';

            if (_map[0][maxj-1] == '.')
                _map[0][maxj-1] = '7';

            if (_map[maxi-1][0] == '.')
                _map[maxi - 1][0] = 'L';

            if (_map[maxi-1][maxj-1] == '.')
                _map[maxi - 1][maxj - 1] = 'J';
        }
        private void GuessTrace(int i, int j)
        {
            if (_map[i][j] != '.') return;
            char c = _map[i][j];
            bool northIsClose, southIsClose, westIsClose, eastIsClose;
            bool fromNorth, fromSouth, fromWest, fromEast;

            northIsClose = i - 1 < 0 || _map[i - 1][j] == '#' || _map[i - 1][j] == 'L' || _map[i - 1][j] == 'J';
            fromNorth = i - 1 >= 0 && (_map[i - 1][j] == 'F' || _map[i - 1][j] == '7' || _map[i - 1][j] == '|');

            southIsClose = i + 1 >= _map.Length || _map[i + 1][j] == '#' || _map[i + 1][j] == '7' || _map[i + 1][j] == 'F';
            fromSouth = i + 1 < _map.Length && (_map[i + 1][j] == 'L' || _map[i + 1][j] == 'J' || _map[i + 1][j] == '|');

            westIsClose = j - 1 < 0 || _map[i][j - 1] == '#' || _map[i][j - 1] == '7' || _map[i][j - 1] == 'J';
            fromWest = j - 1 >= 0 && (_map[i][j-1] == 'F' || _map[i][j-1] == 'L' || _map[i][j-1] == '-');
            
            eastIsClose = j + 1 >= _map[i].Length || _map[i][j + 1] == '#' || _map[i][j + 1] == 'F' || _map[i][j + 1] == 'L';
            fromEast = j + 1 < _map[i].Length && (_map[i][j + 1] == 'J' || _map[i][j + 1] == '7' || _map[i][j + 1] == '-');

            if (fromNorth && fromSouth && !fromEast && !fromWest)
                _map[i][j] = '|';
            else if (fromNorth && fromSouth && !fromEast && !fromWest)
                _map[i][j] = '-';
            else if (!fromNorth && fromSouth && fromEast && !fromWest)
                _map[i][j] = 'F';
            else if (fromNorth && !fromSouth && !fromEast && fromWest)
                _map[i][j] = 'J';
            else if (!fromNorth && fromSouth && !fromEast && fromWest)
                _map[i][j] = '7';
            else if (fromNorth && !fromSouth && fromEast && !fromWest)
                _map[i][j] = 'L';
            else if (northIsClose && southIsClose && !eastIsClose && !westIsClose)
                _map[i][j] = '-';
            else if (!northIsClose && !southIsClose && eastIsClose && westIsClose)
                _map[i][j] = '|';
            else if (northIsClose && !southIsClose && eastIsClose && westIsClose)
                _map[i][j] = 'F';
            else if (!northIsClose && southIsClose && !eastIsClose && westIsClose)
                _map[i][j] = 'L';
            else if (northIsClose && southIsClose &&!eastIsClose && !westIsClose)
                _map[i][j] = 'J';
            else if (northIsClose && !southIsClose && eastIsClose && !westIsClose)
                _map[i][j] = '7';
        }
        private void PrintMainboard()
        {
            Console.WriteLine("###############################");
            Console.WriteLine("####### PRINT MAINBOARD #######");
            Console.WriteLine("###############################");
            Console.WriteLine("");
            for (int i = 0; i < _map.Length; i++)
            {
                for (int j = 0; j < _map[i].Length; j++)
                {
                    Console.Write(_map[i][j]);
                }
                Console.Write('\n');
            }
            Console.WriteLine("");
            Console.WriteLine("###############################");
            Console.WriteLine("#######  END  MAINBOARD #######");
            Console.WriteLine("###############################");
        }
        private bool RemoveDeg2()
        {
            bool hasChanged = false;
            var nodes = _graph.Edges.Where(x => x.Value.Count == 2).Select(x=>x.Key).ToList();
            foreach (var node in nodes)
            {
                var trace = _graph.GetNode(node);
                if (trace.WireLabel == '.')
                {
                    if (trace.North && trace.South)
                    {
                        trace.WireLabel = '|';
                        _map[trace.I][trace.J] = '|';
                        var westNode = _graph.GetNode(string.Concat(trace.I, trace.J - 1));
                        if (westNode != null)
                        {
                            westNode.East = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I, trace.J - 1)));
                        }
                        var eastNode = _graph.GetNode(string.Concat(trace.I, trace.J + 1));
                        if (eastNode != null)
                        {
                            eastNode.West = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I, trace.J + 1)));
                        }
                        hasChanged = true;
                    }
                    if (trace.East && trace.West)
                    {
                        trace.WireLabel = '-';
                        _map[trace.I][trace.J] = '-';
                        var northNode = _graph.GetNode(string.Concat(trace.I-1, trace.J));
                        if (northNode != null)
                        {
                            northNode.South = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I-1, trace.J)));
                        }
                        var southTrace = _graph.GetNode(string.Concat(trace.I-1, trace.J));
                        if (southTrace != null)
                        {
                            southTrace.North = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I+1, trace.J)));
                        }
                        hasChanged = true;
                    }
                    if (trace.North && trace.East)
                    {
                        trace.WireLabel = 'L';
                        _map[trace.I][trace.J] = 'L';
                        var southTrace = _graph.GetNode(string.Concat(trace.I + 1, trace.J));
                        if (southTrace != null)
                        {
                            southTrace.North = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I + 1, trace.J)));
                        }
                        var westTrace = _graph.GetNode(string.Concat(trace.I, trace.J-1));
                        if (westTrace != null)
                        {
                            westTrace.East = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I + 1, trace.J)));
                        }
                        hasChanged = true;
                    }
                    if (trace.North && trace.West)
                    {
                        trace.WireLabel = 'J';
                        _map[trace.I][trace.J] = 'J';
                        var southTrace = _graph.GetNode(string.Concat(trace.I + 1, trace.J));
                        if (southTrace != null)
                        {
                            southTrace.North = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I + 1, trace.J)));
                        }
                        var eastTrace = _graph.GetNode(string.Concat(trace.I, trace.J + 1));
                        if (eastTrace != null)
                        {
                            eastTrace.West = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I, trace.J+1)));
                        }
                        hasChanged = true;
                    }
                    if (trace.South && trace.East)
                    {
                        trace.WireLabel = 'F';
                        _map[trace.I][trace.J] = 'F';
                        var northTrace = _graph.GetNode(string.Concat(trace.I - 1, trace.J));
                        if (northTrace != null)
                        {
                            northTrace.South = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I - 1, trace.J)));
                        }
                        var westTrace = _graph.GetNode(string.Concat(trace.I, trace.J - 1));
                        if (westTrace != null)
                        {
                            westTrace.West = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I, trace.J - 1)));
                        }
                        hasChanged = true;
                    }
                    if (trace.South && trace.West)
                    {
                        trace.WireLabel = '7';
                        _map[trace.I][trace.J] = '7';
                        var northTrace = _graph.GetNode(string.Concat(trace.I - 1, trace.J));
                        if (northTrace != null)
                        {
                            northTrace.South = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I - 1, trace.J)));
                        }
                        var eastTrace = _graph.GetNode(string.Concat(trace.I, trace.J + 1));
                        if (eastTrace != null)
                        {
                            eastTrace.East = false;
                            _graph.RemoveEdge(_graph.GetNode(node), _graph.GetNode(string.Concat(trace.I, trace.J + 1)));
                        }
                        hasChanged = true;
                    }
                }
            }
            return hasChanged;
        }
        public override string GetSolution1Star()
        {
            PrintMainboard();
            BuildGraph();
            PutCorner();

            while (RemoveDeg2()) ;
            //for (int i = 0; i < _map.Length; i++)
            //{
            //    for (int j = 0; j < _map[i].Length; j++)
            //    {
            //        GuessTrace(i, j);
            //    }
            //}
            PrintMainboard();
            return base.GetSolution1Star();
        }

    }
}

