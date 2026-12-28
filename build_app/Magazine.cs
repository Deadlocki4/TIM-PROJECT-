using System;

    public class Magazine
    {
        private string name;
        private Frequency frequency;
        private DateTime issueDate;
        private int circulation;
        private Article[] articles;

        public Magazine(string name, Frequency frequency, DateTime issueDate, int circulation)
        {
            this.name = name;
            this.frequency = frequency;
            this.issueDate = issueDate;
            this.circulation = circulation;
            this.articles = new Article[0];
        }

        public Magazine()
        {
            this.name = "Без названия";
            this.frequency = Frequency.Monthly;
            this.issueDate = DateTime.Now;
            this.circulation = 1000;
            this.articles = new Article[0];
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Frequency Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public DateTime IssueDate
        {
            get { return issueDate; }
            set { issueDate = value; }
        }

        public int Circulation
        {
            get { return circulation; }
            set { circulation = value; }
        }

        public Article[] Articles
        {
            get { return articles; }
            set { articles = value; }
        }

        public double AverageRating
        {
            get
            {
                if (articles == null || articles.Length == 0)
                    return 0.0;

                double sum = 0.0;
                for (int i = 0; i < articles.Length; i++)
                {
                    if (articles[i] != null)
                        sum += articles[i].Rating;
                }
                return sum / articles.Length;
            }
        }

        public bool this[Frequency f]
        {
            get { return frequency == f; }
        }

        public void AddArticles(params Article[] items)
        {
            if (items == null || items.Length == 0)
                return;

            int oldLen = articles.Length;
            Array.Resize(ref articles, oldLen + items.Length);
            for (int i = 0; i < items.Length; i++)
                articles[oldLen + i] = items[i];
        }

        public override string ToString()
        {
            string result = "Журнал: " + name + "\n" +
                            "Периодичность: " + frequency + "\n" +
                            "Дата выхода: " + issueDate.ToShortDateString() + "\n" +
                            "Тираж: " + circulation + "\n" +
                            "Средний рейтинг: " + AverageRating.ToString("F2") + "\n" +
                            "Статьи:\n";

            if (articles == null || articles.Length == 0)
            {
                result += "  (список статей пуст)";
            }
            else
            {
                for (int i = 0; i < articles.Length; i++)
                {
                    result += "  " + (articles[i] != null ? articles[i].ToString() : "null") + "\n";
                }
            }

            return result;
        }

        public virtual string ToShortString()
        {
            return "Журнал: " + name +
                   ", Периодичность: " + frequency +
                   ", Дата выхода: " + issueDate.ToShortDateString() +
                   ", Тираж: " + circulation +
                   ", Средний рейтинг: " + AverageRating.ToString("F2");
        }
    }
