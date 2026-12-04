using AoC2026.Day02;
using log4net;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace AoC2026.Day03
{
    internal class DailyPuzzle03 : DailyPuzzle
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(DailyPuzzle02));

        public DailyPuzzle03(List<string> inputData) 
            : base (inputData.Where(d => d.Length > 0).ToList())
        {
        }



        /// <summary>
        /// Count the number of squares with "#" in the corner.
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        protected override void RunPart1()
        {
            // Always start from the top left corner.
            // There should be a "#" the same distance left, down, and left+down.
            // If not, keep checking.
            // No need to check for squares starting in the last column.

            Part1SanityCheck();

            int numSquaresFound = 0;

            for (int row = 0; row < InputData.Count; row++)
            {
                for (int col = 0; col < InputData[row].Length - 1; col++)
                {
                    // Find the next starting corner (TL).
                    if (InputData[row][col] != '#')
                    {
                        continue;
                    }

                    // We're now on the TL corner.  Find the next "#" after this.
                    for (int x = col + 1; x < InputData[row].Length; x++)
                    {
                        if (InputData[row][x] == '#')
                        {
                            // We've found a potential TR.
                            int distance = x - col;
                            
                            // Verify BL.
                            if (row + distance >= InputData.Count)
                            {
                                // Out of bounds
                                continue;
                            }

                            if (InputData[row + distance][col] != '#')
                            {
                                continue;
                            }

                            // Verify BR
                            if (InputData[row + distance][x] != '#')
                            {
                                continue;
                            }

                            numSquaresFound++;
                        }
                    }
                }
            }


            logger.Info($"Found {numSquaresFound} squares");

        }



        private void Part1SanityCheck()
        {
            // Sanity check: ensure all rows are the same length.
            int minLen = int.MaxValue;
            int maxLen = int.MinValue;
            int lineCount = 0;
            foreach (var line in InputData)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    break;
                }
                int currLen = line.Length;
                minLen = Math.Min(minLen, currLen);
                maxLen = Math.Max(maxLen, currLen);
                lineCount++;
            }

            logger.Debug($"Found {lineCount} lines.  Min = {minLen}, max = {maxLen}.");

            if (minLen != maxLen)
            {
                throw new InvalidDataException("Lines are not equal lengths.");
            }
        }



        protected override void RunPart2()
        {
            // Always start from the top corner.  It will also be the top left for unrotated squares.  This is known as TL.
            // Look for the next "#" to the right or down (col+1).  This will be TR.
            // Get (x,y) diff between TL and TR points.
            // Check for corner at (-y,x) from TL.
            // Check for corner at (x-y, x+y) from TL.
            // No need to check for squares with TL in the last column.

            int numSquaresFound = 0;

            for (int row = 0; row < InputData.Count; row++)
            {
//                logger.Debug($"Checking row {row}.");
                for (int col = 0; col < InputData[row].Length - 1; col++)
                {
//                    logger.Debug($"Checking column {col}.");

                    // Find the starting corner (TL).
                    if (InputData[row][col] != '#')
                    {
                        continue;
                    }

                    Point tl = new(col, row);
//                    logger.Debug($"Found a potential TL at ({tl.X}, {tl.Y})");

                    // Find the TR corner.
                    for (int trRow = row; trRow < InputData.Count; trRow++)
                    {
                        for (int trCol = col + 1; trCol < InputData[trRow].Length; trCol++)
                        {
                            if (InputData[trRow][trCol] != '#')
                            {
                                continue;
                            }
                            Point tr = new(trCol, trRow);

                            var diff = tl.Diff(tr);

                            // BL should be offset from TL by (-diff.Y, diff.X).
                            // BR is offset from TR by the same.
                            Point bl = new(tl.X - diff.Y, tl.Y + diff.X);
                            Point br = new(tr.X - diff.Y, tr.Y + diff.X);

                            char? blChar = GetChar(bl);
                            if (blChar is null || blChar.Value != '#')
                            {
                                continue;
                            }
                            char? brChar = GetChar(br);
                            if (brChar is null || brChar.Value != '#')
                            {
                                continue;
                            }
                            logger.Debug($"Found a square at ({tl.X}, {tl.Y}), ({tr.X}, {tr.Y}), ({br.X}, {br.Y}), ({bl.X}, {bl.Y}).");
                            numSquaresFound++;
                        }
                    }
                }
            }

            logger.Info($"Found {numSquaresFound} squares.");
        }


        private char? GetChar(Point p)
        {
//            logger.Debug($"Getting character at line {p.Y}, col {p.X}...");
            if (p.Y >= InputData.Count || p.Y < 0)
            {
                return null;
            }
            if (p.X >= InputData[p.Y].Length || p.X < 0)
            {
                return null;
            }
            return InputData[p.Y][p.X];
        }



        private class Point
        {
            public int X { get; set; }
            public int Y { get; set; }

            public Point(int x, int y)
            {
                this.X = x;
                this.Y = y;
            }

            public Point Diff(Point p2)
            {
                return new Point(p2.X - X, p2.Y - Y);
            }
        }

    }
}
