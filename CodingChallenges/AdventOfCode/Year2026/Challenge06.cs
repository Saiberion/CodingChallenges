using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms.VisualStyles;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge06 : Challenge
    {
        private int GetNeighbors(int sideLength, int x, int y)
        {
            int n;
            if ((x == 0) || (x == (sideLength - 1)))
            {
                if ((y == 0) || (y == (sideLength - 1)))
                {
                    n = 2;
                }
                else
                {
                    n = 3;
                }
            }
            else
            {
                n = 4;
            }
            return n;
        }

        public override void Solve()
        {
            Dictionary<int, List<int>> wireInstructions = [];

            foreach (string s in Input)
            {
                string[] splitted = s.Split(['-', ','], StringSplitOptions.RemoveEmptyEntries);

                int id = int.Parse(splitted[0]);

                if (wireInstructions.TryAdd(id, []))
                {
                    for (int i = 1; i < splitted.Length; i++)
                    {
                        int connectedTo = int.Parse(splitted[i]);
                        wireInstructions[id].Add(connectedTo);

                        if (!wireInstructions.TryAdd(connectedTo, [id]))
                        {
                            wireInstructions[connectedTo].Add(id);
                        }
                    }
                }
                else
                {
                    for (int i = 1; i < splitted.Length; i++)
                    {
                        int connectedTo = int.Parse(splitted[i]);
                        wireInstructions[id].Add(connectedTo);

                        if (!wireInstructions.TryAdd(connectedTo, [id]))
                        {
                            wireInstructions[connectedTo].Add(id);
                        }
                    }
                }
            }

            int gridLength = (int)Math.Sqrt(wireInstructions.Count);

            int[,] lightgrid = new int[gridLength, gridLength];

            for (int y = 0; y < lightgrid.GetLength(1); y++)
            {
                for (int x = 0; x < lightgrid.GetLength(0); x++)
                {
                    int neighbors = GetNeighbors(gridLength, x, y);

                    if (lightgrid[x, y] == 0)
                    {
                        foreach(KeyValuePair<int, List<int>> kvp in wireInstructions)
                        {
                            if (kvp.Value.Count == neighbors)
                            {
                                lightgrid[x, y] = kvp.Key;
                                break;
                            }
                        }
                    }
                }
            }

            Part1Solution = "TBD";

            Part2Solution = "TBD";
        }
    }
}
