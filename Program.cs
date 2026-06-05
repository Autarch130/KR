using System;
using System.Collections.Generic;
using WarehouseManagement.Core;
using WarehouseManagement.Models;
using WarehouseManagement.Exceptions;

namespace WarehouseManagement
{
    class Program
    {
        static void Main()
        {
            Warehouse warehouse = new Warehouse(100);

            Product p1 = new Product("A001", "Ноутбук", 50000, 10);
            Product p2 = new Product("B002", "Мышь", 1500, 8);
            Product p3 = new Product("C003", "Клавиатура", 3000, 3);

            warehouse.AddItem(p1);
            warehouse.AddItem(p2);
            warehouse.AddItem(p3);

            warehouse.OnStockCriticallyLow += (wh, prod) =>
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ВНИМАНИЕ! Остаток товара {prod.ArticleCode} - {prod.Name} критически мал: {prod.Quantity} шт.");
                Console.ResetColor();
            };

            Console.WriteLine("1. Проверка индексатора:");
            Console.WriteLine($"Товар A001: {warehouse["A001"].Name}, остаток: {warehouse["A001"].Quantity}\n");

            Console.WriteLine("2. Неявное преобразование Product в decimal:");
            decimal totalCost = p1;
            Console.WriteLine($"Общая стоимость ноутбуков: {totalCost} руб.\n");

            Console.WriteLine("3. Явное преобразование Product в string:");
            string info = (string)p1;
            Console.WriteLine($"{info}\n");

            Console.WriteLine("4. Операторы + и -:");
            p1 += 3;
            Console.WriteLine($"Ноутбуков после +3: {p1.Quantity}");
            p1 -= 2;
            Console.WriteLine($"Ноутбуков после -2: {p1.Quantity}\n");

            Console.WriteLine("5. Событие при критическом остатке:");
            warehouse.RemoveItem("B002", 5);
            Console.WriteLine($"Мышей осталось: {warehouse["B002"].Quantity}\n");

            Console.WriteLine("6. Обработка OutOfStockException:");
            try
            {
                warehouse.RemoveItem("C003", 10);
            }
            catch (OutOfStockException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}