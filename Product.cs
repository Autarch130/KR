using System;
using WarehouseManagement.Exceptions;

namespace WarehouseManagement.Models
{
    public class Product
    {
        public string ArticleCode { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product(string articleCode, string name, decimal price, int quantity)
        {
            ArticleCode = articleCode;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public static implicit operator decimal(Product p)
        {
            return p.Price * p.Quantity;
        }

        public static explicit operator string(Product p)
        {
            return $"{p.ArticleCode} - {p.Name}";
        }

        public static Product operator +(Product p, int amount)
        {
            p.Quantity += amount;
            return p;
        }

        public static Product operator -(Product p, int amount)
        {
            if (p.Quantity - amount < 0)
                throw new OutOfStockException($"Недостаточно товара {p.ArticleCode}. В наличии: {p.Quantity}, запрошено: {amount}");
            p.Quantity -= amount;
            return p;
        }
    }
}