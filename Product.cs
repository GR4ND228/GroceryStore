using System;

namespace GroceryStore
{
    // Класс представляет товар в магазине
    public class Product
    {
        // Уникальный идентификатор товара
        public int Id { get; set; }

        // Название товара
        public string Name { get; set; }

        // Цена товара в рублях
        public decimal Price { get; set; }

        // Количество товара на складе
        public int Quantity { get; set; }

        // Категория товара (молочные, хлеб, напитки и т.д.)
        public string Category { get; set; }

        // Срок годности товара
        public DateTime ExpiryDate { get; set; }

        // Конструктор для создания нового товара
        public Product(int id, string name, decimal price, int quantity, string category, DateTime expiryDate)
        {
            Id = id;
            Name = name;

            // Защита от отрицательной цены
            Price = price < 0 ? 0 : price;

            // Защита от отрицательного количества
            Quantity = quantity < 0 ? 0 : quantity;

            Category = category;
            ExpiryDate = expiryDate;

            // Проверка срока годности при создании
            if (expiryDate < DateTime.Now)
            {
                Console.WriteLine($"ВНИМАНИЕ! У товара {name} истек срок годности!");
            }
        }

        // Проверка, не истек ли срок годности
        public bool IsExpired()
        {
            return ExpiryDate < DateTime.Now;
        }

        // Красивое строковое представление товара для отображения
        public override string ToString()
        {
            string expiryStatus;
            if (IsExpired())
            {
                expiryStatus = " (ПРОСРОЧЕНО!)";
            }
            else
            {
                expiryStatus = $" (годен до: {ExpiryDate:dd.MM.yyyy})";
            }

            return $"{Name} ({Category}) - {Price} руб. ({Quantity} шт.){expiryStatus}";
        }

        // Проверка, достаточно ли товара на складе и не просрочен ли он
        public bool IsAvailable(int requestedQuantity)
        {
            return Quantity >= requestedQuantity && !IsExpired();
        }

        // Продажа товара (уменьшение количества)
        public bool Sell(int quantity)
        {
            if (IsAvailable(quantity))
            {
                Quantity -= quantity;
                return true;
            }
            return false;
        }
    }
}   