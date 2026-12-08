using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge08 : Challenge
    {
        public override void Solve()
        {
            string seed = "";
            int pwstart = 0;
            int pwlength = 0;
            
            StringBuilder pwGenerator = new();

            foreach(string s in Input)
            {
                string[] splitted = s.Split([": "], StringSplitOptions.RemoveEmptyEntries);
                if (splitted[0].Equals("Seed"))
                {
                    seed = splitted[1];
                }
                else if (splitted[0].Equals("Password start"))
                {
                    pwstart = int.Parse(splitted[1]);
                }
                else if (splitted[0].Equals("Password length"))
                {
                    pwlength = int.Parse(splitted[1]);
                }
            }

            pwGenerator.Append(seed);
            int step = 0;
            do
            {
                step++;
                char[] charArray = pwGenerator.ToString().Substring(step - 1, step).ToCharArray();
                Array.Reverse(charArray);
                pwGenerator.Append(new string(charArray));
            } while (pwGenerator.Length < (pwstart + pwlength));

            Part1Solution = pwGenerator.ToString().Substring(pwstart - 1, pwlength);

            Part2Solution = "TBD";
        }
    }
}
