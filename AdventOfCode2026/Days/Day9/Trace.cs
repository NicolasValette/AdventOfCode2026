using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Days.Day9
{
    internal class Trace
    {
        public bool North;
        public bool West;
        public bool East;
        public bool South;
        public char WireLabel;
        public string NodeLabel;
        public int I;
        public int J;
        public Trace(string label)
        {
            North = false;
            South = false;
            West = false;
            East = false;
            WireLabel = '.';
            NodeLabel = label;
        }
        public override string ToString()
        {
            return string.Concat(I,J);
        }
    }
}
