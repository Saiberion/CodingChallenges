using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge01 : Challenge
    {
        public override void Solve()
        {
            int[] ids = new int[1000];

            foreach(string idText in Input)
            {
                int id = int.Parse(idText);
                ids[id]++;
            }

            int[] mostCommon = new int [3];
            int[] leastCommon = new int [3];

            for (int i = 0; i < mostCommon.Length; i++)
            {
                int max = int.MinValue;
                int min = int.MaxValue;
                for (int j = 0; j < ids.Length; j++)
                {
                    if (ids[j] > max)
                    {
                        max = ids[j];
                        mostCommon[i] = j;
                    }
                    if (ids[j] < min && ids[j] > 0)
                    {
                        min = ids[j];
                        leastCommon[i] = j;
                    }
                }
                ids[mostCommon[i]] = 0;
                ids[leastCommon[i]] = 0;
            }

            Part1Solution = (mostCommon[0] * mostCommon[1] * mostCommon[2]).ToString();

            Part2Solution = (leastCommon[0] * leastCommon[1] * leastCommon[2]).ToString();
        }
    }
}
