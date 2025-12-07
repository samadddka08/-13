using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp33
{
    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }

        public Employee(string name, string position, decimal salary, DateTime hireDate)
        {
            Name = name;
            Position = position;
            Salary = salary;
            HireDate = hireDate;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Сотрудник: {Name}, Должность: {Position}, Зарплата: {Salary:C}, Принят: {HireDate:dd.MM.yyyy}");
        }
    }

    public class Manager : Employee
    {
        public int TeamSize { get; set; }

        public Manager(string name, decimal salary, DateTime hireDate, int teamSize)
            : base(name, "Менеджер", salary, hireDate)
        {
            TeamSize = teamSize;
        }

        public void ConductMeeting()
        {
            Console.WriteLine($"Менеджер {Name} проводит собрание с командой из {TeamSize} человек.");
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Размер команды: {TeamSize}");
        }
    }

    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }

        public Developer(string name, decimal salary, DateTime hireDate, string language)
            : base(name, "Разработчик", salary, hireDate)
        {
            ProgrammingLanguage = language;
        }

        public void WriteCode()
        {
            Console.WriteLine($"Разработчик {Name} пишет код на {ProgrammingLanguage}.");
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Язык программирования: {ProgrammingLanguage}");
        }
    }

    public class Director : Employee
    {
        public string Department { get; set; }

        public Director(string name, decimal salary, DateTime hireDate, string department)
            : base(name, "Директор", salary, hireDate)
        {
            Department = department;
        }

        public void ApproveBudget()
        {
            Console.WriteLine($"Директор {Name} утверждает бюджет для отдела {Department}.");
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Отдел: {Department}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система учета персонала\n");

            Employee emp1 = new Manager("Иван Петров", 80000, new DateTime(2020, 5, 10), 5);
            Employee emp2 = new Developer("Анна Сидорова", 90000, new DateTime(2019, 3, 15), "C#");
            Employee emp3 = new Director("Ольга Иванова", 150000, new DateTime(2015, 7, 22), "Разработка");

            Employee[] employees = { emp1, emp2, emp3 };

            foreach (var emp in employees)
            {
                emp.PrintInfo();
                if (emp is Manager manager) manager.ConductMeeting();
                if (emp is Developer dev) dev.WriteCode();
                if (emp is Director dir) dir.ApproveBudget();
                Console.WriteLine();
            }
        }
    }
}
