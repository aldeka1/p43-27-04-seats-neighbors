static class DoorPlace
{
    // Условие: README.md, пункт 3.
    public static string NearestToDoor(char[,] plan, int doorRow, int doorCol)
    {
        string result = "нет";
        int best = int.MaxValue;

        for (int r = 0; r < plan.GetLength(0); r++)
        {
            for (int c = 0; c < plan.GetLength(1); c++)
            {
                if (plan[r, c] != '.') continue;

                int distance = System.Math.Abs(r - doorRow) + System.Math.Abs(c - doorCol);
                if (distance < best)
                {
                    best = distance;
                    result = $"ряд {r + 1}, место {c + 1}";
                }
            }
        }

        return result;
    }
}