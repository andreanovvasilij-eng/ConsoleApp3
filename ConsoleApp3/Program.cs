using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            Car car2 = new Car("Lada", "Granta", 200);
            Car car3 = new Car("Lada", "Calina", 180);
            car1.PrintInfo(); Console.WriteLine();
            car2.PrintInfo(); Console.WriteLine();
            car3.PrintInfo(); Console.WriteLine();

            Console.WriteLine("Всего " + Car.GetCountCars());
           
        }
    }
    class Car
    {
        public string Brand;
        public string Model;
        public int Speed;
        public static int Count;
        public Car()
            {
            Brand = "Неизвестно";
            Model = "Неизвестно";
            Speed = 0;
            Count++;
            }
        public Car(string brand, string model, int speed)
        {
            Brand = brand;
            Model = model;
            Speed = speed;
            Count++;
        }
        public static int GetCountCars()
        {
            return Count;
        }
        public  void PrintInfo()
        {
            Console.WriteLine($"Бренд - {Brand}");
            Console.WriteLine($"Модель  - {Model}");
            Console.WriteLine($"Скорость - {Speed}");
            Console.WriteLine($"Количество - {Count}");
        }
       

    }
}
    
    

