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
            public string Name;
        }

        public override void Solve()
        {
            List<Location> locationList = [];
            List<Location> locationRescan = [];
            Dictionary<string, Location> knownLocations = [];
            string searchLocation = "SHOVEL";

            foreach (string line in Input)
            {
                string[] splitted = line.Split([' ', ','],  StringSplitOptions.RemoveEmptyEntries);
                Location loc = new();
                loc.Name = splitted[0];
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
                locationList.Add(loc);
            }

            bool locationUpdated;
            do
            {
                locationUpdated = false;
                foreach (Location loc in locationList)
                {
                    if (loc.PositionType == 0)
                    {
                        if (!knownLocations.TryAdd(loc.Name, loc))
                        {
                            throw new Exception("Location already existing");
                        }
                    }
                    else if (loc.PositionType == 1)
                    {
                        Location? locN1, locN2;

                        if (knownLocations.TryGetValue(loc.locationNames[0], out locN1) && (locN1 != null) && (locN1.PositionType == 0) &&
                            knownLocations.TryGetValue(loc.locationNames[1], out locN2) && (locN2 != null) && (locN2.PositionType == 0))
                        {
                            loc.X = (locN2.X - locN1.X) / 2 + locN1.X;
                            loc.Y = (locN2.Y - locN1.Y) / 2 + locN1.Y;
                            loc.PositionType = 0;
                            
                            if (!knownLocations.TryAdd(loc.Name, loc))
                            {
                                throw new Exception("Location already existing");
                            }
                        }
                        else
                        {
                            locationRescan.Add(loc);
                        }
                    }
                    else if (loc.PositionType == 2)
                    {
                        Location? locRel;
                        if (knownLocations.TryGetValue(loc.locationNames[0], out locRel) && (locRel != null) && (locRel.PositionType == 0))
                        {
                            loc.X += locRel.X;
                            loc.Y += locRel.Y;
                            loc.PositionType = 0;
                            
                            if (!knownLocations.TryAdd(loc.Name, loc))
                            {
                                throw new Exception("Location already existing");
                            }
                        }
                        else if (knownLocations.TryGetValue(loc.Name, out locRel) && (locRel != null) && (locRel.PositionType == 0))
                        {
                            loc.X += locRel.X;
                            loc.Y += locRel.Y;
                            loc.PositionType = 0;
                            loc.Name = loc.locationNames[0];
                            
                            if (!knownLocations.TryAdd(loc.Name, loc))
                            {
                                throw new Exception("Location already existing");
                            }
                        }
                        else
                        {
                            locationRescan.Add(loc);
                        }
                    }
                    
                }

                locationList.Clear();
                locationList.AddRange(locationRescan);
                locationRescan.Clear();

                //if (UseTestData)
                //{
                    if (knownLocations.ContainsKey("SHOVEL"))
                    {
                        break;
                    }
                /*}
                else
                {
                    if (knownLocations.ContainsKey("SHOVEL") && knownLocations.ContainsKey("X"))
                    {
                        break;
                    }
                }*/
            } while(true);

            Part1Solution = $"{knownLocations["SHOVEL"].X},{knownLocations["SHOVEL"].Y}";

            if (knownLocations.ContainsKey("X"))
            {
                Part2Solution = $"{knownLocations["X"].X},{knownLocations["X"].Y}";
            }
            else
            {
                Part2Solution = "TBD";
            }
        }
    }
}
