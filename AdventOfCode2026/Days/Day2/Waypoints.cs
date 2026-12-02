using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Days.Day2
{
    internal class Waypoints
    {
        private char[] _pattern = new char[] { 'r', 'o', 'y', 'g' , 'b', 'v'};
        private int _currentPoint;
        public Waypoints(int start)
        {
            _currentPoint = start;
        }

        public int GoNextPosition(char direction)
        {
            int distance = 0;
            if (_pattern[_currentPoint] == direction)
            {
                return _pattern.Length;
            }
            while (_pattern[(_currentPoint + distance) % _pattern.Length] != direction)
            {
                distance++;
            }
            _currentPoint = (_currentPoint + distance) % _pattern.Length;
            return distance;
        }
        public long RearrangeDistance(string program)
        {
            long distance = 0;
            int nbR = program.Count(x => x == 'r');
            int nbO = program.Count(x => x == 'o');
            int nbY = program.Count(x => x == 'y');
            int nbG = program.Count(x => x == 'g');
            int nbB = program.Count(x => x == 'b');
            int nbV = program.Count(x => x == 'v');
            int dist = 0;
            // R
            if (nbR > 0)
            { 
                distance += (nbR) * 6;
               
                if (nbV > 0)
                    distance += 5;
                else if (nbB > 0)
                    distance += 4;
                else if (nbG > 0)
                    distance += 3;
                else if (nbY > 0)
                    distance += 2;
                else if (nbO > 0)
                    distance += 1;
            }
            //V
            if (nbV > 0)
            {
                distance += (nbV - 1) * 6;
                if (nbB > 0)
                    distance += 5;
                else if (nbG > 0)
                    distance += 4;
                else if (nbY > 0)
                    distance += 3;
                else if (nbO > 0)
                    distance += 2;
            }
            //B
            if (nbB > 0)
            {
                distance += (nbB - 1) * 6;
                if (nbG > 0)
                    distance += 5;
                else if (nbY > 0)
                    distance += 4;
                else if (nbO > 0)
                    distance += 3;
            }
            //G
            if (nbG > 0)
            {
                distance += (nbG - 1) * 6;
                if (nbY > 0)
                    distance += 5;
                else if (nbO > 0)
                    distance += 4;
            }
            //Y
            if (nbY > 0)
            {
                distance += (nbY - 1) * 6;
                if (nbO > 0)
                    distance += 5;
            }
            //O
            if (nbO > 0)
            {
                distance += (nbO - 1) * 6;
            }
            
            return distance;
        }

    }
}
