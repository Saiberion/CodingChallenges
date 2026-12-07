using CodingChallenges;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingChallenges.AdventOfCode.Year2026
{
    public class Challenge07 : Challenge
    {
        private class Location
        {
            public int X;
            public int Y;
            public int PositionType;
            public string[] locationNames;
        }

        public override void Solve()
        {
            Dictionary<string, List<Location>> locationList = [];

            foreach (string line in Input)
            {
                string[] splitted = line.Split([' ', ','],  StringSplitOptions.RemoveEmptyEntries);
                Location loc = new();
                if (splitted.Length == 5)
                {
                    // absolute location
                    loc.X = int.Parse(splitted[3]);
                    loc.Y = int.Parse(splitted[4]);
                    loc.PositionType = 0;
                }
                else if (splitted[2].Equals("between"))
                {
                    loc.PositionType = 1;
                    loc.locationNames = [splitted[3], splitted[5]];
                }
                else
                {
                    //relative
                    loc.X = int.Parse(splitted[2]);
                    loc.Y = int.Parse(splitted[3]);
                    loc.PositionType = 2;
                    loc.locationNames = [splitted[5]];
                }



                if (!locationList.TryAdd(splitted[0], [loc]))
                {
                    locationList[splitted[0]].Add(loc);
                }
            }

            bool locationUpdated;
            do
            {
                locationUpdated = false;
                foreach (var kvp in locationList)
                {
                    if (kvp.Value.Count == 1)
                    {
                        Location l = kvp.Value[0];
                        if (l.PositionType == 2)
                        {
                            List<Location> locRel;
                            if (locationList.TryGetValue(l.locationNames[0], out locRel) && (locRel.Count == 1) && (locRel[0].PositionType == 0))
                            {
                                l.X += locRel[0].X;
                                l.Y += locRel[0].Y;
                                l.PositionType = 0;
                                locationUpdated = true;
                            }
                        }
                        else if (l.PositionType == 1)
                        {
                            List<Location> n1, n2;
                            if ((locationList.TryGetValue(l.locationNames[0], out n1) && (n1.Count == 1) && (n1[0].PositionType == 0)) && (locationList.TryGetValue(l.locationNames[1], out n2) && (n2.Count == 1) && (n2[0].PositionType == 0)))
                            {
                                l.X = (n2[0].X - n1[0].X) / 2 + n1[0].X;
                                l.Y = (n2[0].Y - n1[0].Y) / 2 + n1[0].Y;
                                l.PositionType = 0;
                                locationUpdated = true;
                            }
                        }
                    }
                    else
                    {
                        List<Location> workList = new(kvp.Value);
                        bool hasAbsolute = false;
                        Location locAbs = new();
                        foreach(Location w in workList)
                        {
                            if (w.PositionType == 0)
                            {
                                hasAbsolute = true;
                                locAbs = w;
                                break;
                            }   
                        }
                        if (hasAbsolute)
                        {
                            kvp.Value.Clear();
                            kvp.Value.Add(locAbs);
                            locationUpdated = true;
                        }
                    }
                }

                if (!locationList.ContainsKey("X"))
                {
                    if (locationList["SHOVEL"][0].PositionType == 0)
                    {
                        break;
                    }
                }
                else
                {
                    if ((locationList["SHOVEL"][0].PositionType == 0) && (locationList["X"][0].PositionType == 0))
                    {
                        break;
                    }
                }
            } while(locationUpdated);

            Part1Solution = $"{locationList["SHOVEL"][0].X},{locationList["SHOVEL"][0].Y}";

            if (locationList.ContainsKey("X"))
            {
                Part2Solution = $"{locationList["X"][0].X},{locationList["X"][0].Y}";
            }
            else
            {
                Part2Solution = "TBD";
            }
        }
    }
}
