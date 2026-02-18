using System;
using System.Collections.Generic;

namespace GroceryStore
{
    // Класс представляет корзину покупок покупателя
    public class ShoppingCart
    {
        // Словарь для хранения товаров и их количества в корзине
        private Dictionary<Product, int> items = new Dictionary<Product, int>();

        // Добавление товара в корзину
        public bool AddItem(Product product, int quantity)
        {
            // Проверяем, не просрочен ли товар
            if (product.IsExpired())
            {
                Console.WriteLine($"Товар {product.Name} просрочен и не может быть продан!");
                return false;
            }

            // Проверяем, достаточно ли товара на складе
            if (!product.IsAvailable(quantity))
            {
                // Если товара нет совсем, не добавляем в корзину
                if (product.Quantity > 0)
                {
                    // Добавляем только доступное количество
                    items[product] = product.Quantity;
                    Console.WriteLine($"Добавлено только {product.Quantity} шт. (доступно)");
                    return false;
                }
                return false;
            }

            // Если товар уже есть в корзине, увеличиваем количество
            if (items.ContainsKey(product))
                items[product] += quantity;
            else
                items[product] = quantity;

            return true;
        }

        // Расчет общей стоимости всех товаров в корзине
        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (var item in items)
                total += item.Key.Price * item.Value;
            return total;
        }

        // Отображение содержимого корзины
        public void ShowCart()
        {
            Console.WriteLine("=== КОРЗИНА ПОКУПОК ===");

            if (items.Count == 0)
            {
                Console.WriteLine("Корзина пуста");
                return;
            }

            foreach (var item in items)
                Console.WriteLine($"{item.Key.Name} x {item.Value} = {item.Key.Price * item.Value} руб.");

            Console.WriteLine($"\nОбщая сумма: {CalculateTotal()} руб.");
        }

        // Очистка корзины
        public void Clear() => items.Clear();

        // Получение всех товаров из корзины
        public Dictionary<Product, int> GetItems() => items;
    }
}