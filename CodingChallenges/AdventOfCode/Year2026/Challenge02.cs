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
            int distanceTraveled= 0;
            int maxDistance = 0;
            Dictionary<char, int> waypointCounts = new(){ { 'r', 0 }, { 'o', 0 }, { 'y', 0 }, { 'g', 0 }, { 'b', 0 }, { 'v', 0 } };

            for (int i = 0; i < Input[0].Length; i++)
            {
                waypointCounts[Input[0][i]]++;

                do {
                    distanceTraveled++;
                    if (++waypointPos == waypoints.Length)
                    {
                        waypointPos = 0;
                    }
                } while(waypoints[waypointPos] != Input[0][i]);
            }

            Part1Solution = distanceTraveled.ToString();

            // max distance ordering: r, v, b, g, y, o

            waypointPos = 0;
            for (int j = 0; j < (waypoints.Length - 1); j++)
            {
                maxDistance += waypointCounts[waypoints[waypointPos]] * waypoints.Length;

                for (int k = 1; k < waypoints.Length; k++)
                {
                    waypointPos += waypoints.Length - 1;
                    waypointPos %= waypoints.Length;
                    if (waypointPos == 0)
                    {
                        break;
                    }

                    if (waypointCounts[waypoints[waypointPos]] > 0)
                    {
                        maxDistance += waypoints.Length - k;
                        waypointCounts[waypoints[waypointPos]]--;
                        break;
                    }
                }
            }

            Part2Solution = maxDistance.ToString();
        }
    }
}
