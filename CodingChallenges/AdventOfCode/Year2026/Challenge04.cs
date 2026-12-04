using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge04 : Challenge
    {
        public override void Solve()
        {
            int instructionCount = 0;
            int maxBarcodeLength = 0;
            Dictionary<int, char> barcodeColors = new() { { 0, 'r' }, { 1, 'o' }, { 2, 'y' }, { 3, 'g' }, { 4, 'b' }, { 5, 'v' } };
            
            foreach(string s in Input)
            {                
                Dictionary<char, int> charCount = [];
                maxBarcodeLength = Math.Max(maxBarcodeLength, s.Length);

                // count barcode colors
                foreach(char c in s)
                {
                    if (charCount.TryAdd(c, 1) == false)
                    {
                        charCount[c]++;
                    }
                }

                if (charCount.Count == 1)
                {
                    // all barcode colors unknown or only created from one color --> only one instruction required to 'fix'
                    instructionCount++;
                }
                else
                {
                    
                }
            }


            Part1Solution = "TBD";

            Part2Solution = "TBD";
        }
    }
}
