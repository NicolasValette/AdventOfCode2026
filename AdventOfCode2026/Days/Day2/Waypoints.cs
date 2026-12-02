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

    }
}
