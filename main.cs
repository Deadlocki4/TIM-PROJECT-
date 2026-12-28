using System;

public class Program
{
    public static void Main(string[] args)
    {
        Magazine magazine = new Magazine();

        Console.WriteLine(magazine.ToShortString());
        Console.WriteLine();

        Console.WriteLine("Weekly: " + magazine[Frequency.Weekly]);
        Console.WriteLine("Monthly: " + magazine[Frequency.Monthly]);
        Console.WriteLine("Yearly: " + magazine[Frequency.Yearly]);

        Console.WriteLine();

        magazine.Name = "Наука и жизнь";
        magazine.Frequency = Frequency.Weekly;
        magazine.IssueDate = new DateTime(2024, 6, 15);
        magazine.Circulation = 7500;
        magazine.Articles = new Article[0];

        Console.WriteLine(magazine.ToString());
        Console.WriteLine();

        Person p1 = new Person("Иван", "Петров",
            new DateTime(2000, 5, 12));

        Person p2 = new Person("Анна", "Сидорова",
            new DateTime(1999, 3, 10));

        Person p3 = new Person("Олег", "Кузнецов",
            new DateTime(2001, 7, 20));

        Article a1 = new Article(p1, "Новые технологии", 4.5);
        Article a2 = new Article(p2, "Космос сегодня", 5.0);
        Article a3 = new Article(p3, "Искусственный интеллект", 4.8);

        magazine.AddArticles(a1, a2, a3);

        Console.WriteLine(magazine.ToString());
        Console.WriteLine();

        Console.WriteLine("Введите количество строк и столбцов");
        Console.WriteLine("Разделители: пробел, запятая, точка с запятой");

        string input = Console.ReadLine();

        char[] separators = { ' ', ',', ';' };

        string[] numbers = input.Split(separators,
            StringSplitOptions.RemoveEmptyEntries);

        int nrow = int.Parse(numbers[0]);
        int ncolumn = int.Parse(numbers[1]);

        int total = nrow * ncolumn;

        Article[] arr1 = new Article[total];
        Article[,] arr2 = new Article[nrow, ncolumn];
        Article[][] arr3 = new Article[nrow][];

        for (int i = 0; i < total; i++)
        {
            arr1[i] = new Article();
        }

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                arr2[i, j] = new Article();
            }
        }

        for (int i = 0; i < nrow; i++)
        {
            arr3[i] = new Article[ncolumn];

            for (int j = 0; j < ncolumn; j++)
            {
                arr3[i][j] = new Article();
            }
        }

        int start;
        int time1;
        int time2;
        int time3;

        start = Environment.TickCount;

        for (int i = 0; i < total; i++)
        {
            arr1[i].Rating = 5;
        }

        time1 = Environment.TickCount - start;

        start = Environment.TickCount;

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                arr2[i, j].Rating = 5;
            }
        }

        time2 = Environment.TickCount - start;

        start = Environment.TickCount;

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                arr3[i][j].Rating = 5;
            }
        }

        time3 = Environment.TickCount - start;

        Console.WriteLine();
        Console.WriteLine("Количество строк: " + nrow);
        Console.WriteLine("Количество столбцов: " + ncolumn);
        Console.WriteLine("Количество элементов: " + total);

        Console.WriteLine("Одномерный массив: " + time1 + " мс");
        Console.WriteLine("Прямоугольный массив: " + time2 + " мс");
        Console.WriteLine("Ступенчатый массив: " + time3 + " мс");
    }
}
