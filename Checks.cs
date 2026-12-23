// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        char[,] plan = ClassRoom.Plan;
        char[,] full = ClassRoom.FromRows("XX", "X#");

        Check("CountNeighbors(ряд 2, место 2)", Neighbors.CountNeighbors(plan, 1, 1), 7);
        Check("CountNeighbors(ряд 1, место 1, угол)", Neighbors.CountNeighbors(plan, 0, 0), 2);
        Check("CountNeighbors(ряд 5, место 7, угол)", Neighbors.CountNeighbors(plan, 4, 6), 1);
        Check("CountNeighbors(все вокруг заняты)", Neighbors.CountNeighbors(ClassRoom.FromRows("XXX", "X.X", "XXX"), 1, 1), 8);
        Check("CountNeighbors(один ряд \"X.X\")", Neighbors.CountNeighbors(ClassRoom.FromRows("X.X"), 0, 1), 2);
        Check("CountNeighbors(одно место \"X\")", Neighbors.CountNeighbors(ClassRoom.FromRows("X"), 0, 0), 0);

        Check("QuietestSeat(класс)", QuietPlace.QuietestSeat(plan), "ряд 5, место 1");
        Check("QuietestSeat(\"X..\")", QuietPlace.QuietestSeat(ClassRoom.FromRows("X..")), "ряд 1, место 3");
        Check("QuietestSeat(свободных нет)", QuietPlace.QuietestSeat(full), "нет");

        Check("NearestToDoor(класс, дверь у ряда 1, места 1)", DoorPlace.NearestToDoor(plan, 0, 0), "ряд 1, место 3");
        Check("NearestToDoor(класс, дверь у ряда 1, места 7)", DoorPlace.NearestToDoor(plan, 0, 6), "ряд 1, место 6");
        Check("NearestToDoor(класс, дверь у ряда 5, места 3)", DoorPlace.NearestToDoor(plan, 4, 2), "ряд 4, место 3");
        Check("NearestToDoor(свободных нет)", DoorPlace.NearestToDoor(full, 0, 0), "нет");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
