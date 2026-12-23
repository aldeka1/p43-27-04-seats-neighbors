// Схема вымышленного компьютерного класса. Этот файл НЕ МЕНЯТЬ.
// '.' — свободное место, 'X' — занятое, '#' — места нет (проход).

static class ClassRoom
{
    // Plan[r, c]: r — номер ряда минус 1, c — номер места минус 1.
    public static readonly char[,] Plan = FromRows(
        "XX.#X.X",
        "X.X#.XX",
        "XXX#X..",
        ".X.#..X",
        "..X#X..");

    // Собирает двумерный массив из строк одинаковой длины: одна строка — один ряд.
    public static char[,] FromRows(params string[] rows)
    {
        char[,] plan = new char[rows.Length, rows[0].Length];
        for (int r = 0; r < rows.Length; r++)
            for (int c = 0; c < rows[r].Length; c++)
                plan[r, c] = rows[r][c];
        return plan;
    }
}
