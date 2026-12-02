using static System.Math;

static class Day02
{
    public static int PartOne(string input)
    {
        int distance = 0;
        int previousWaypointValue = 1;

        foreach(char waypoint in input)
        {
            int currentWaypointValue = waypoint switch
            {
                'r' => 1,
                'o' => 2,
                'y' => 3,
                'g' => 4,
                'b' => 5,
                'v' => 6,
                _ => throw new ArgumentException("Input not formatted correctly.")
            };

            distance += (currentWaypointValue - previousWaypointValue) > 0 ? currentWaypointValue - previousWaypointValue : currentWaypointValue - previousWaypointValue + 6;
            previousWaypointValue = currentWaypointValue;
        }

        return distance;
    }

    public static string PartTwo(string input)
    {
        return "";
    }
}