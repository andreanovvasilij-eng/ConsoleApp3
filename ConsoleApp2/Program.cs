using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double usd = 90.00;
            double euro = 98.00;
            Console.WriteLine($"Текущий курс. Доллар: {usd} Евро: {euro}");
            Console.WriteLine("Сколько доларов и евро вы хотите обменять?");
            double countConvertUsd = Convert.ToDouble(Console.ReadLine());
            double RubUsd = CurrencyConventer.ConvertUsdToRub(countConvertUsd);
            Console.WriteLine($"Вы обменяли {countConvertUsd:F2} долларов. Получили {RubUsd:F2} рублей");
            double countConvertEuro = Convert.ToDouble(Console.ReadLine());
            double RubEuro = CurrencyConventer.ConvertEuroToRub(countConvertEuro);
            Console.WriteLine($"Вы обменяли {countConvertEuro} евро. Получили {RubEuro:F2} рублей");
        }
        class CurrencyConventer
        {
            public static double UsdToRubTare = 90.00;
            public static double EuroToRunTare = 98.00;
            public static void SetRetres(double usdRate, double euroTare)
                {
                 UsdToRubTare = usdRate;
                 EuroToRunTare = euroTare;
                }
            public static double ConvertUsdToRub(double usd)
            {
                return usd * UsdToRubTare;
            }
            public static double ConvertEuroToRub(double euro)
            {
                return euro * EuroToRunTare;
            }
        }
    } 
}
