using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge11 : Challenge
    {
        public override void Solve()
        {
            long acc;
            long idPart1 = 0;
            long countPart2 = 0;

            for (long locID = int.MinValue; locID <= int.MaxValue; locID++)
            {
                acc = locID;
                for (int i = 0; i < Input.Count; i++)
                {
                    string[] splitted = Input[i].Split([' '], StringSplitOptions.RemoveEmptyEntries);
                    
                    bool condition = false;
                    if (splitted.Length > 5)
                    {
                        // check condition first
                        long compareValue = long.Parse(splitted[8]);
                        
                        if (splitted[7].Equals("<"))
                        {
                            if (acc < compareValue)
                            {
                                condition = true;
                            }
                        }
                        else // if (splitted[7].Equals(">"))
                        {
                            if (acc > compareValue)
                            {
                                condition = true;
                            }
                        }
                    }
                    else
                    {
                        condition = true;
                    }

                    if (condition)
                    {
                        long val;
                        if (splitted[3].Equals("+"))
                        {
                            val = long.Parse(splitted[4]);
                            acc += val;
                        }
                        else // if (splitted[3].Equals("-"))
                        {
                            val = long.Parse(splitted[2]);
                            acc = val - acc;
                        }
                    }
                }
                if (locID == 2026)
                {
                    idPart1 = acc;
                }
                if (acc == 2026)
                {
                    countPart2++;
                }
            }

            Part1Solution = idPart1.ToString();

            Part2Solution = countPart2.ToString();
        }
    }
}
