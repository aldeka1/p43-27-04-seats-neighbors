static class Neighbors
{
    // Условие: README.md, пункт 1.
    public static int CountNeighbors(char[,] plan, int row, int col)
    {
        int count = 0;

        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                if (r < 0 || r >= plan.GetLength(0) || c < 0 || c >= plan.GetLength(1))
                    continue;
                
                if (r == row && c == col)
                    continue;

                if (plan[r, c] == 'X')
                    count++;
            }
        }

        return count;
    }
}