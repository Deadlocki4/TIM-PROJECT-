using System;
using System.Diagnostics;

public class Program
{
    public static void Main(string[] args)
    {
        Magazine magazine = new Magazine("Наука и жизнь", Frequency.Monthly, new DateTime(2024, 5, 1), 5000);
        Console.WriteLine(magazine.ToShortString());
        Console.WriteLine();


        Console.WriteLine(magazine[Frequency.Weekly]);
        Console.WriteLine(magazine[Frequency.Monthly]);
        Console.WriteLine(magazine[Frequency.Yearly]);
        Console.WriteLine();

        magazine.Name = "Техника молодежи";
        magazine.Frequency = Frequency.Weekly;
        magazine.IssueDate = new DateTime(2024, 6, 15);
        magazine.Circulation = 7500;
        Console.WriteLine(magazine.ToString());
        Console.WriteLine();

        magazine.AddArticles(
            new Article(new Person("Иван", "Петров"), "Новые технологии", 4.5),
            new Article(new Person("Анна", "Сидорова"), "Космос сегодня", 5.0),
            new Article(new Person("Олег", "Кузнецов"), "Искусственный интеллект", 4.8)
        );
        Console.WriteLine(magazine.ToString());
        Console.WriteLine();

        int n = 1000, m = 1000, total = n * m;

        Article[] oneDim = new Article[total];
        Article[,] rect = new Article[n, m];
        Article[][] jagged = new Article[n][];
        for (int i = 0; i < n; i++)
            jagged[i] = new Article[m];

        Article sample = new Article(new Person("Тест", "Тестов"), "Статья", 3.0);

        Stopwatch sw = Stopwatch.StartNew();
        for (int i = 0; i < total; i++) oneDim[i] = sample;
        sw.Stop();
        Console.WriteLine("1D заполнение: " + sw.ElapsedMilliseconds + " мс");

        sw.Restart();
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) rect[i, j] = sample;
        sw.Stop();
        Console.WriteLine("2D прямоугольный заполнение: " + sw.ElapsedMilliseconds + " мс");

        sw.Restart();
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) jagged[i][j] = sample;
        sw.Stop();
        Console.WriteLine("2D ступенчатый заполнение: " + sw.ElapsedMilliseconds + " мс");

        sw.Restart();
        double sum = 0;
        for (int i = 0; i < total; i++) sum += oneDim[i].Rating;
        sw.Stop();
        Console.WriteLine("1D чтение: " + sw.ElapsedMilliseconds + " мс");

        sw.Restart();
        sum = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) sum += rect[i, j].Rating;
        sw.Stop();
        Console.WriteLine("2D прямоугольный чтение: " + sw.ElapsedMilliseconds + " мс");

        sw.Restart();
        sum = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) sum += jagged[i][j].Rating;
        sw.Stop();
        Console.WriteLine("2D ступенчатый чтение: " + sw.ElapsedMilliseconds + " мс");
    }
}
