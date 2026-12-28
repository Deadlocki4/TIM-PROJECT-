using System;

public enum Frequency
{
    Weekly,
    Monthly,
    Yearly
}

public class Article
{
    public Person Author { get; set; }
    public string Title { get; set; }
    public double Rating { get; set; }

    public Article(Person a, string t, double r)
    {
        Author = a;
        Title = t;
        Rating = r;
    }

    public Article()
    {
        Author = new Person();
        Title = "Статья";
        Rating = 0;
    }

    public override string ToString()
    {
        return "Автор: " + Author +
               ", Название: " + Title +
               ", Рейтинг: " + Rating;
    }
}
