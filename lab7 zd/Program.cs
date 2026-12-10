using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string choice = "";

        while (choice != "0")
        {
            Console.WriteLine("=== Книжка в бібліотеці ===");
            Console.WriteLine("1 — Довідка");
            Console.WriteLine("2 — Табулювання вартості книги");
            Console.WriteLine("3 — Таблиця надходження книг");
            Console.WriteLine("0 — Вихід");
            Console.Write("Ваш вибір: ");
            choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowInfo();
                    Pause();
                    break;
                case "2":
                    ShowFunctionTable();
                    Pause();
                    break;
                case "3":
                    ShowSummaryTable();
                    Pause();
                    break;
                case "0":
                    Console.WriteLine("До побачення!");
                    break;
                default:
                    Console.WriteLine("Неправильний пункт меню.");
                    Pause();
                    break;
            }
        }
    }

    static void ShowInfo()
    {
        Console.WriteLine("Тема проєкту: Книжка в бібліотеці");
        Console.WriteLine("Головна сутність: книга.");
        Console.WriteLine("Поля книги:");
        Console.WriteLine("Назва — string;");
        Console.WriteLine("Автор — string;");
        Console.WriteLine("Рік видання — int;");
        Console.WriteLine("Жанр — string;");
        Console.WriteLine("Кількість сторінок — int;");
        Console.WriteLine("Видавництво — string;");
        Console.WriteLine("Кількість примірників — int.");
    }

    static void ShowFunctionTable()
    {
        Console.WriteLine("Вартість книги залежно від кількості сторінок:");
        Console.WriteLine("Сторінки      Вартість, грн");

        for (double pages = 50; pages <= 225; pages += 25)
        {
            double price = pages * 0.8 + 20;
            Console.WriteLine($"{pages,8:F1}{price,16:F2}");
        }
    }

    static void ShowSummaryTable()
    {
        Console.Write("Кількість категорій (рядків): ");

        if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
        {
            Console.WriteLine("Помилка введення!");
            return;
        }

        Console.Write("Кількість місяців (стовпців): ");

        if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
        {
            Console.WriteLine("Помилка введення!");
            return;
        }

        if (rows > 10 || cols > 10)
        {
            Console.WriteLine("Максимум 10 рядків і стовпців.");
            return;
        }

        int[,] data = new int[10, 10];
        int[] colTotals = new int[10];
        int grandTotal = 0;

        Console.Write("Категорія / місяць");

        for (int c = 1; c <= cols; c++)
            Console.Write($"{"Місяць " + c,12}");

        Console.WriteLine($"{"Разом",12}");

        for (int r = 0; r < rows; r++)
        {
            int rowTotal = 0;
            Console.Write($"{"Жанр " + (r + 1),-20}");

            for (int c = 0; c < cols; c++)
            {
                data[r, c] = (r + 1) * 2 + (c + 1);
                rowTotal += data[r, c];
                colTotals[c] += data[r, c];

                Console.Write($"{data[r, c],12}");
            }

            grandTotal += rowTotal;
            Console.WriteLine($"{rowTotal,12}");
        }

        Console.Write($"{"Разом",-20}");

        for (int c = 0; c < cols; c++)
            Console.Write($"{colTotals[c],12}");

        Console.WriteLine($"{grandTotal,12}");
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу...");
        Console.ReadKey(true);
        Console.Clear();
    }
}