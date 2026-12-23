static class QuietPlace
{
    // Условие: README.md, пункт 2.
    public static string QuietestSeat(char[,] plan)
    {
        string result = "нет";
        int best = 9; 

        for (int r = 0; r < plan.GetLength(0); r++)
        {
            for (int c = 0; c < plan.GetLength(1); c++)
            {
                if (plan[r, c] != '.') continue;

                int count = Neighbors.CountNeighbors(plan, r, c);
                if (count < best)
                {
                    best = count;
                    result = $"ряд {r + 1}, место {c + 1}";
                }
            }
        }

        return result;
    }
}