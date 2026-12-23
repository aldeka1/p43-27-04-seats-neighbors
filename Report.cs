// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print()
    {
        char[,] plan = ClassRoom.Plan;

        Console.WriteLine("Сколько занятых вокруг каждого свободного места:");
        for (int r = 0; r < plan.GetLength(0); r++)
        {
            string line = $"{r + 1} |";
            for (int c = 0; c < plan.GetLength(1); c++)
                line += " " + (plan[r, c] == '.' ? Neighbors.CountNeighbors(plan, r, c).ToString() : plan[r, c].ToString());
            Console.WriteLine(line);
        }
        Console.WriteLine($"Самое тихое место: {QuietPlace.QuietestSeat(plan)}");
        Console.WriteLine($"Ближе всего к двери у ряда 1, места 1: {DoorPlace.NearestToDoor(plan, 0, 0)}");
    }
}
