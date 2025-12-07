using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp36
{
    public class Course
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }

        public Course(string title, string description, string author, decimal price)
        {
            Title = title;
            Description = description;
            Author = author;
            Price = price;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Курс: {Title}");
            Console.WriteLine($"  Автор: {Author}, Цена: {Price:C}");
            Console.WriteLine($"  Описание: {Description}");
        }

        public virtual void StartLearning()
        {
            Console.WriteLine($"Начало обучения по курсу '{Title}'");
        }
    }

    public class VideoCourse : Course
    {
        public int VideoCount { get; set; }
        public int TotalMinutes { get; set; }

        public VideoCourse(string title, string description, string author, decimal price, int videoCount, int totalMinutes)
            : base(title, description, author, price)
        {
            VideoCount = videoCount;
            TotalMinutes = totalMinutes;
        }

        public override void StartLearning()
        {
            base.StartLearning();
            Console.WriteLine($"  Тип: Видеокурс. Вам доступно {VideoCount} видео общей продолжительностью {TotalMinutes} минут.");
            Console.WriteLine("  Запуск видеоплеера");
        }

        public void PlayVideo(int videoNumber)
        {
            Console.WriteLine($"  Воспроизведение видео №{videoNumber} из курса '{Title}'.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Тип: Видеокурс, Видео: {VideoCount}, Длительность: {TotalMinutes} мин.");
        }
    }

    public class TextCourse : Course
    {
        public int ChapterCount { get; set; }
        public int TotalPages { get; set; }

        public TextCourse(string title, string description, string author, decimal price, int chapters, int pages)
            : base(title, description, author, price)
        {
            ChapterCount = chapters;
            TotalPages = pages;
        }

        public override void StartLearning()
        {
            base.StartLearning();
            Console.WriteLine($"  Тип: Текстовый курс. Вам доступно {ChapterCount} глав, {TotalPages} страниц.");
            Console.WriteLine("  Открытие текстового материала");
        }

        public void OpenChapter(int chapter)
        {
            Console.WriteLine($"  Открыта глава №{chapter} из курса '{Title}'.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Тип: Текстовый курс, Глав: {ChapterCount}, Страниц: {TotalPages}");
        }
    }

    public class InteractiveCourse : Course
    {
        public int ExerciseCount { get; set; }
        public bool HasAutoCheck { get; set; }

        public InteractiveCourse(string title, string description, string author, decimal price, int exercises, bool autoCheck)
            : base(title, description, author, price)
        {
            ExerciseCount = exercises;
            HasAutoCheck = autoCheck;
        }

        public override void StartLearning()
        {
            base.StartLearning();
            Console.WriteLine($"  Тип: Интерактивный курс. Вам доступно {ExerciseCount} упражнений.");
            Console.WriteLine($"  Система автоматической проверки: {(HasAutoCheck ? "Включена" : "Отключена")}");
            Console.WriteLine("  Запуск интерактивной среды");
        }

        public void SubmitExercise(int exerciseNum)
        {
            Console.WriteLine($"  Упражнение №{exerciseNum} отправлено на проверку.");
            if (HasAutoCheck) Console.WriteLine("  Результат: Верно!");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Тип: Интерактивный курс, Упражнений: {ExerciseCount}, Автопроверка: {HasAutoCheck}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система образовательных курсов\n");

            Course[] courses = {
            new VideoCourse("C# для начинающих", "Основы языка C#", "Иван Программистов", 4999, 45, 720),
            new TextCourse("Алгоритмы и структуры данных", "Подробное руководство", "Анна Алгоритмова", 3499, 15, 450),
            new InteractiveCourse("Web-разработка с нуля", "Практический курс", "Петр Верстальщиков", 8999, 120, true)
        };

            Console.WriteLine("Доступные курсы:");
            foreach (var course in courses)
            {
                course.DisplayInfo();
                Console.WriteLine();
            }

            Console.WriteLine("\nДемо процесса обучения:");
            foreach (var course in courses)
            {
                course.StartLearning();
                if (course is VideoCourse vc) vc.PlayVideo(1);
                if (course is TextCourse tc) tc.OpenChapter(1);
                if (course is InteractiveCourse ic) ic.SubmitExercise(1);

                Console.WriteLine();
            }
        }
    }
}
