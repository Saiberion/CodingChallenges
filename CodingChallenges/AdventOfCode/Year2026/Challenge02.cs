using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge02 : Challenge
    {
        public override void Solve()
        {
            string waypoints = "roygbv";
            int waypointPos = 0;
            int distanceTravlled= 0;
            Dictionary<char, int> waypointCounts = new(){ { 'r', 0 }, { 'o', 0 }, { 'y', 0 }, { 'g', 0 }, { 'b', 0 }, { 'v', 0 } };

            for (int i = 0; i < Input[0].Length; i++)
            {
                waypointCounts[Input[0][i]]++;

                do {
                    distanceTravlled++;
                    if (++waypointPos == waypoints.Length)
                    {
                        waypointPos = 0;
                    }
                } while(waypoints[waypointPos] != Input[0][i]);
            }

            Part1Solution = distanceTravlled.ToString();

            // max distance ordering: r, v, b, g, y, o

            Part2Solution = (waypointCounts['r'] * 6 + (waypointCounts['v'] - 1) * 6 + (waypointCounts['b'] - 1) * 6 + (waypointCounts['g'] - 1) * 6 + (waypointCounts['y'] - 1) * 6 + (waypointCounts['o'] - 1) * 6 + 5 * 5).ToString();
        }
    }
}
