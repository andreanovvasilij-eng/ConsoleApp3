using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product("Хлеб", 50, 10);
            Product product1 = new Product("Молоко", 80, 5);
            Product product2 = new Product("Сыр", 200, 3);
            Console.WriteLine("Доступные товары:");
            product.PrintInfo();
            product1.PrintInfo();
            product2.PrintInfo();
            Console.WriteLine("Сколько продать хлеба?");
            int Bread = Convert.ToInt32(Console.ReadLine());
            product.Sell(Bread);
            Console.WriteLine($"Текущее количество выручки {Product.GetTotalRevenue()}");
            int Milk = Convert.ToInt32(Console.ReadLine());
            product1.Sell(Milk);
            Console.WriteLine($"Текущее количество выручки {Product.GetTotalRevenue()}");
            int Cheese = Convert.ToInt32(Console.ReadLine());
            product2.Sell(Cheese);
            Console.WriteLine($"Общее количество выручки {Product.GetTotalRevenue()}");
        }

        class Product
        {
            public string Name;
            public double Price;
            public int Quantily;
            public static double totalRevenue;
            public Product(string name, double price, int quantily)
            {
                Name = name;
                Price = price;
                Quantily = quantily;
            }
            public void Sell(int soldCount)
            {
                if (soldCount <= Quantily)
                {
                    totalRevenue = soldCount * Price;
                    Quantily -= soldCount;
                    Console.WriteLine("Товар продан");
                }
                else
                {
                    Console.WriteLine("Недостаточно товара");
                }
            }
            public static double GetTotalRevenue()
            {
                return totalRevenue;
            }
            public static void ReserRevenue()
            {
                totalRevenue = 0;
                Console.WriteLine("Сумма выручки обнулена");
            }
            public void PrintInfo()
            {
                Console.WriteLine($"Товар {Name}, Цена {Price} руб, количество {Quantily}");
            }
        }
    }
}


