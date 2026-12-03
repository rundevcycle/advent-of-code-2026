using log4net;
using System;
using System.Collections.Generic;
using System.Text;

namespace AoC2026.Day02
{
    internal class DailyPuzzle02 : DailyPuzzle
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(DailyPuzzle02));


        private const string Route = "roygbv";


        public DailyPuzzle02(List<string> inputData) : base(inputData)
        {
            // Nothing to do with today's data set.
        }


        protected override void RunPart1()
        {
            int distanceTravelled = 0;
            char lastStation = 'r';

            foreach (var nextStation in InputData[0].ToCharArray())
            {
                logger.Debug($"Last station: {lastStation}; next station: {nextStation}.");
                distanceTravelled += CalcDistance(lastStation, nextStation);
                lastStation = nextStation;
            }

            logger.Info($"Total distance travelled: {distanceTravelled}.");
        }



        protected override void RunPart2()
        {
            int distanceTravelled = 0;
            char lastStation = 'r';


            string newRoute = "";

            string remainingRoute = InputData[0];
            for (int i = 0; i < InputData[0].Length; i++)
            {
                // Calculate distances from the last station to each station in the remaining route.
                Dictionary<char, int> distances = new();

                foreach (char nextStation in remainingRoute.ToCharArray())
                {
                    if (!distances.Keys.Contains(nextStation))
                    {
                        distances.Add(nextStation, CalcDistance(lastStation, nextStation));
                    }
                }

                // Sort the distances from largest to smallest.
                var sortedDistances = distances.OrderByDescending(o => o.Value);

                // Get the station letter of the first one in the sorted list.
                char farthestStation = sortedDistances.First().Key;
                int nextDistance = sortedDistances.First().Value;

                logger.Debug($"Farthest station is {farthestStation} @ {nextDistance} away.");

                // Add this station to the new route.
                newRoute += farthestStation;
                distanceTravelled += nextDistance;

                // Remove this station from the remaining route.
                remainingRoute = remainingRoute.Remove(remainingRoute.IndexOf(farthestStation), 1);

                logger.Debug($"Remaining route: {remainingRoute}");

                // Repeat until there's nothing left.
                lastStation = farthestStation;
            }

            logger.Info($"New route: {newRoute}");
            logger.Info($"Total distance travelled: {distanceTravelled}.");
        }



        private int CalcDistance(char firstStation, char secondStation)
        {
            int distance = 0;

            int firstPosition = Route.IndexOf(firstStation);
            int secondPosition = Route.IndexOf(secondStation);

            if (firstPosition < secondPosition)
            {
                distance = secondPosition - firstPosition;
            }
            else
            {
                distance = Route.Length + secondPosition - firstPosition;
            }

            return distance;

        }

    }
}
