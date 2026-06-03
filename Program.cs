using System;
using System.Globalization;

namespace MyProgramm
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите цену товара");

            string priceInput = Console.ReadLine()!.Replace(',', '.');
            decimal price = decimal.Parse(priceInput, CultureInfo.InvariantCulture);

            Console.Write("Введите процент скидки: ");

            int discountPercent = int.Parse(Console.ReadLine()!);

            decimal savings = price * discountPercent / 100m;

            decimal finalPrice = price - savings;

            Console.WriteLine("\n--- Результаты расчёта ---");
            Console.WriteLine($"Исходная цена:       {price:C}");
            Console.WriteLine($"Размер скидки:       {discountPercent}%");
            Console.WriteLine($"Сумма экономии:      {savings:C}");
            Console.WriteLine($"Итоговая цена:       {finalPrice:C}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}


