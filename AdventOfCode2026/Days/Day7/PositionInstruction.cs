using System;
using System.Collections.Generic;
using System.Text;
using Toolbox.Datas;

namespace AdventOfCode2026.Days.Day7
{
    internal abstract class PositionInstruction
    {
        public string Label { get; set; }
    }

    internal class PositionValue : PositionInstruction
    {
        public Coord2D<int> Coord { get; set; }

        public PositionValue(string label, int xCoord, int yCoord)
        {
            Coord = new Coord2D<int>(xCoord, yCoord);
            Label = label;
        }
    }
    internal class BetweenPosition : PositionInstruction
    {
        public string FirstLabel { get; set; }
        public string SecondLabel { get; set; }
        public BetweenPosition (string label, string first, string second)
        {
            Label = label;
            FirstLabel = first;
            SecondLabel = second;
        }
    }
    internal class RelativePosition : PositionInstruction
    {
        public string RelativeLabel { get; set; }
        public int Xoffset { get; set; }
        public int Yoffset { get; set; }

        public RelativePosition (string label, string relativeLabel, int xoffset, int yoffset)
        {
            Label = label;
            RelativeLabel = relativeLabel;
            Xoffset = xoffset;
            Yoffset = yoffset;
        }
    }
    internal class MixPosition : PositionInstruction
    {
        public RelativePosition RelPos;
        public BetweenPosition BetPos;
        public MixPosition (string label, string first, string second, string relativeLabel, int xoffset, int yoffset)
        {
            Label = label;
            RelPos = new RelativePosition(label, relativeLabel, xoffset, yoffset);
            BetPos = new BetweenPosition(label, first, second);
        }
    }
}
