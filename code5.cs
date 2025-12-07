using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp37
{
    public class Animal
    {
        protected string Species { get; set; }
        protected int Age { get; set; }
        protected string Habitat { get; set; }
        protected string Diet { get; set; }

        public Animal(string species, int age, string habitat, string diet)
        {
            Species = species;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }

        public virtual void MakeSound()
        {
            Console.WriteLine($"{Species} издает звук.");
        }

        public virtual void Eat()
        {
            Console.WriteLine($"{Species} питается {Diet}.");
        }

        public virtual void Sleep()
        {
            Console.WriteLine($"{Species} спит в {Habitat}.");
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Вид: {Species}, Возраст: {Age} лет, Среда обитания: {Habitat}, Рацион: {Diet}");
        }
    }

    public class Mammal : Animal
    {
        public string FurType { get; set; }
        public int GestationPeriod { get; set; }

        public Mammal(string species, int age, string habitat, string diet, string furType, int gestation)
            : base(species, age, habitat, diet)
        {
            FurType = furType;
            GestationPeriod = gestation;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} издает характерный для млекопитающего звук.");
        }

        public void FeedYoung()
        {
            Console.WriteLine($"{Species} кормит детенышей молоком.");
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Класс: Млекопитающее, Тип меха: {FurType}, Беременность: {GestationPeriod} мес.");
        }
    }

    public class Bird : Animal
    {
        public double Wingspan { get; set; }
        public string NestingType { get; set; }

        public Bird(string species, int age, string habitat, string diet, double wingspan, string nesting)
            : base(species, age, habitat, diet)
        {
            Wingspan = wingspan;
            NestingType = nesting;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} поет или издает птичий крик.");
        }

        public void Fly()
        {
            Console.WriteLine($"{Species} летает с размахом крыльев {Wingspan} м.");
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Класс: Птица, Размах крыльев: {Wingspan} м, Тип гнездования: {NestingType}");
        }
    }

    public class Reptile : Animal
    {
        public string SkinType { get; set; }
        public int PreferredTemperature { get; set; }

        public Reptile(string species, int age, string habitat, string diet, string skinType, int temp)
            : base(species, age, habitat, diet)
        {
            SkinType = skinType;
            PreferredTemperature = temp;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} шипит или издает тихий звук.");
        }

        public void Bask()
        {
            Console.WriteLine($"{Species} греется при температуре {PreferredTemperature}°C.");
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Класс: Рептилия, Тип кожи: {SkinType}, Предпочитаемая температура: {PreferredTemperature}°C");
        }
    }

    public class Fish : Animal
    {
        public string ScaleType { get; set; }
        public int DepthRange { get; set; }

        public Fish(string species, int age, string habitat, string diet, string scaleType, int depth)
            : base(species, age, habitat, diet)
        {
            ScaleType = scaleType;
            DepthRange = depth;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} не издает звуков (или издает очень тихие).");
        }

        public void Swim()
        {
            Console.WriteLine($"{Species} плавает на глубине до {DepthRange} м.");
        }

        public override void Eat()
        {
            base.Eat();
            Console.WriteLine($"  (Поглощает пищу, открывая и закрывая рот)");
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"  Класс: Рыба, Тип чешуи: {ScaleType}, Глубина обитания: до {DepthRange} м");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система учета животных в зоопарке\n");

            Animal[] animals = {
            new Mammal("Африканский лев", 5, "Саванна", "мясо", "короткая шерсть", 4),
            new Bird("Орел-беркут", 3, "Горы", "мелкие животные", 2.3, "на скалах"),
            new Reptile("Королевский питон", 2, "Террариум", "грызуны", "чешуя", 28),
            new Fish("Клоунская рыба", 1, "Аквариум", "планктон", "ктенодная", 15)
        };

            Console.WriteLine("Каталог животных:");
            foreach (var animal in animals)
            {
                animal.PrintInfo();
                Console.WriteLine();
            }

            Console.WriteLine("\nЕжедневный распорядок:");
            foreach (var animal in animals)
            {
                Console.WriteLine($"{animal.GetType().Name}");
                animal.MakeSound();
                animal.Eat();
                animal.Sleep();
                if (animal is Mammal mammal) mammal.FeedYoung();
                if (animal is Bird bird) bird.Fly();
                if (animal is Reptile reptile) reptile.Bask();
                if (animal is Fish fish) fish.Swim();

                Console.WriteLine();
            }
        }
    }
}
