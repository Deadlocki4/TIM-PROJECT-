using System;
    public class Person
    {
        private string _name;
        private string _surname;
        private DateTime _birthDate;

        public Person(string name, string surname, DateTime birthDate)
        {
            _name = name;
            _surname = surname;
            _birthDate = birthDate;
        }

        public Person()
        {
            _name = "Иванчик";
            _surname = "Иванов";
            _birthDate = new DateTime(2000, 1, 1);
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Surname
        {
            get { return _surname; }
            set { _surname = value; }
        }

        public DateTime BirthDate
        {
            get { return _birthDate; }
            set { _birthDate = value; }
        }

        public int BirthYear
        {
            get { return _birthDate.Year; }
            set { _birthDate = new DateTime(value, _birthDate.Month, _birthDate.Day); }
        }

        public override string ToString()
        {
            return $"Имя: {_name}, Фамилия: {_surname}, Дата рождения: {_birthDate.ToShortDateString()}";
        }

        public virtual string ToShortString()
        {
            return $"{_name} {_surname}";
        }
    }
