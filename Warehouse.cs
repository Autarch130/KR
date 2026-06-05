using System;
using System.Collections.Generic;
using WarehouseManagement.Interfaces;
using WarehouseManagement.Models;
using WarehouseManagement.Exceptions;

namespace WarehouseManagement.Core
{
    public delegate void WarehouseHandler(Warehouse warehouse, Product product);

    public class Warehouse : IStorage
    {
        private Dictionary<string, Product> products = new Dictionary<string, Product>();
        private int capacity;

        public Warehouse(int capacity)
        {
            this.capacity = capacity;
        }

        public int Capacity => capacity;

        public event WarehouseHandler OnStockCriticallyLow;

        public void AddItem(Product item)
        {
            if (products.ContainsKey(item.ArticleCode))
            {
                products[item.ArticleCode] += item.Quantity;
            }
            else
            {
                products.Add(item.ArticleCode, item);
            }
        }

        public void RemoveItem(string itemCode, int quantity)
        {
            if (!products.ContainsKey(itemCode))
                throw new KeyNotFoundException($"Товар с артикулом {itemCode} не найден.");

            Product p = products[itemCode];

            if (p.Quantity < quantity)
                throw new OutOfStockException($"Недостаточно товара {itemCode}. Доступно: {p.Quantity}, требуется: {quantity}");

            p -= quantity;

            if (p.Quantity < 5)
            {
                OnStockCriticallyLow?.Invoke(this, p);
            }

            if (p.Quantity == 0)
                products.Remove(itemCode);
        }

        public Product this[string articleCode]
        {
            get
            {
                if (products.ContainsKey(articleCode))
                    return products[articleCode];
                else
                    throw new KeyNotFoundException($"Товар с артикулом {articleCode} не найден.");
            }
        }
    }
}