using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    public class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryItem(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
            IsAvailable = true;
        }

        public virtual void CheckOut()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"Материал '{Title}' выдан.");
            }
            else
            {
                Console.WriteLine($"Материал '{Title}' уже выдан.");
            }
        }

        public virtual void Return()
        {
            IsAvailable = true;
            Console.WriteLine($"Материал '{Title}' возвращен.");
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"'{Title}' ({Author}, {Year} г.) - {(IsAvailable ? "Доступно" : "Выдано")}");
        }
    }

    public class Book : LibraryItem
    {
        public int PageCount { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string author, int year, int pageCount, string isbn)
            : base(title, author, year)
        {
            PageCount = pageCount;
            ISBN = isbn;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Тип: Книга, Страниц: {PageCount}, ISBN: {ISBN}");
        }
    }

    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Periodicity { get; set; }

        public Magazine(string title, string author, int year, int issueNumber, string periodicity)
            : base(title, author, year)
        {
            IssueNumber = issueNumber;
            Periodicity = periodicity;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Тип: Журнал, Номер: {IssueNumber}, Периодичность: {Periodicity}");
        }
    }

    public class DVD : LibraryItem
    {
        public int DurationMinutes { get; set; }
        public string Rating { get; set; }

        public DVD(string title, string director, int year, int duration, string rating)
            : base(title, director, year)
        {
            DurationMinutes = duration;
            Rating = rating;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Тип: DVD, Продолжительность: {DurationMinutes} мин., Рейтинг: {Rating}");
        }
    }

    public class Audiobook : LibraryItem
    {
        public int DurationHours { get; set; }
        public string Narrator { get; set; }

        public Audiobook(string title, string author, int year, int durationHours, string narrator)
            : base(title, author, year)
        {
            DurationHours = durationHours;
            Narrator = narrator;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Тип: Аудиокнига, Длительность: {DurationHours} ч., Диктор: {Narrator}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Библиотечная система\n");

            LibraryItem[] catalog = {
            new Book("Война и мир", "Лев Толстой", 1869, 1225, "978-5-389-01234-5"),
            new Magazine("National Geographic", "НГ Редакция", 2023, 5, "Ежемесячный"),
            new DVD("Интерстеллар", "Кристофер Нолан", 2014, 169, "PG-13"),
            new Audiobook("1984", "Джордж Оруэлл", 1949, 11, "Иван Иванов")
        };

            Console.WriteLine("Каталог библиотеки:");
            foreach (var item in catalog)
            {
                item.PrintInfo();
            }
            Console.WriteLine();

            catalog[0].CheckOut();
            catalog[2].CheckOut();
            catalog[0].CheckOut();
            Console.WriteLine();

            catalog[0].Return();
            Console.WriteLine();

            Console.WriteLine("Все книги в каталоге:");
            foreach (var item in catalog)
            {
                if (item is Book book)
                {
                    book.PrintInfo();
                }
            }
        }
    }
}
