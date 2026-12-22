enum Frequency { Weekly, Monthly, Yearly }

class Article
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

    public Article() : this(new Person(), "Статья", 0) { }

    public override string ToString() => $"{Author} {Title} {Rating}";
}
