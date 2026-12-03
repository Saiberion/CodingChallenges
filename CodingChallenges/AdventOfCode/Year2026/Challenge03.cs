using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge03 : Challenge
    {
        private bool isSquare(char[,] forest, int x, int y, int size)
        {
            return forest[x, y] == '#' && forest[x + size, y] == '#' && forest[x, y + size] == '#' && forest[x + size, y + size] == '#';
        }

        private int countSquares(char[,] forest, int x, int y)
        {
            int maxSquareSize = Math.Min(forest.GetLength(0) - x, forest.GetLength(1) - y);
            int squares = 0;

            for (int nextx = x + 1; nextx < (x + maxSquareSize); nextx++)
            {
                if (isSquare(forest, x, y, nextx - x))
                {
                    squares++;
                }
            }
            return squares;
        }

        private void Solve(List<string> input)
        {
            char[,] forest = new char[input[0].Length, input.Count];
            int squares = 0;
            for (int l = 0; l < input.Count; l++)
            {
                for (int c = 0; c < input[l].Length; c++)
                {
                    forest[c, l] = input[l][c];
                }
            }

            for (int y = 0; y < forest.GetLength(1); y++)
            {
                for (int x = 0; x < forest.GetLength(0); x++)
                {
                     squares += countSquares(forest, x, y);
                }
            }

            Part1Solution = squares.ToString();

            Part2Solution = "TBD";
        }

        public override void Solve()
        {
            if (UseTestData)
            {
                for (int t = 0; t < TestInput.Count; t++)
                {
                    Solve(TestInput[t]);
                }
            }
            
            Solve(PuzzleInput);
        }
    }
}
