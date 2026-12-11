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
            long acc = 2026;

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

            Part1Solution = acc.ToString();

            Part2Solution = "TBD";
        }
    }
}
