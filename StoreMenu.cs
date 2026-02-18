using System;
using System.Collections.Generic;
using System.Linq;

namespace GroceryStore
{
    public class StoreMenu
    {
        private StoreManager manager;

        public StoreMenu()
        {
            manager = new StoreManager();
            InitializeStoreData();
        }

        private void InitializeStoreData()
        {
            // Добавляем товары С ДАТАМИ
            manager.AddProduct(new Product(1, "Молоко", 85, 50, "Молочные", DateTime.Now.AddDays(7)));
            manager.AddProduct(new Product(2, "Хлеб", 45, 100, "Хлеб", DateTime.Now.AddDays(3)));
            manager.AddProduct(new Product(3, "Яблоки", 120, 30, "Фрукты", DateTime.Now.AddDays(14)));
            manager.AddProduct(new Product(4, "Колбаса", 250, 20, "Мясо", DateTime.Now.AddDays(10)));
            manager.AddProduct(new Product(5, "Вода", 60, 80, "Напитки", DateTime.Now.AddYears(1)));
        }

        public void ShowProductsByCategory()
        {
            Console.WriteLine("=== КАТАЛОГ ТОВАРОВ ===");
            var groupedProducts = manager.GetAllProducts().GroupBy(p => p.Category);

            foreach (var group in groupedProducts)
            {
                Console.WriteLine($"\n--- {group.Key.ToUpper()} ---");
                foreach (var product in group)
                {
                    Console.WriteLine(product);
                }
            }
        }

        public void ProcessPurchase()
        {
            Console.WriteLine("=== ОФОРМЛЕНИЕ ПОКУПКИ ===");

            Console.Write("Введите номер телефона: ");
            string phone = Console.ReadLine();

            Customer customer = manager.FindCustomerByPhone(phone);

            if (customer == null)
            {
                Console.Write("Введите имя покупателя: ");
                string name = Console.ReadLine();
                Console.Write("Введите начальный баланс: ");
                decimal balance = decimal.Parse(Console.ReadLine());

                customer = manager.RegisterCustomer(name, phone, balance);
                Console.WriteLine($"Создан новый покупатель: {customer.Name}");
            }
            else
            {
                Console.WriteLine($"Добро пожаловать, {customer.Name}!");
            }

            ShowProductsByCategory();

            bool shopping = true;
            while (shopping)
            {
                Console.Write("\nВведите ID товара (или 0 для завершения): ");
                if (!int.TryParse(Console.ReadLine(), out int productId) || productId == 0)
                {
                    shopping = false;
                    continue;
                }

                var product = manager.GetAllProducts().FirstOrDefault(p => p.Id == productId);

                if (product == null)
                {
                    Console.WriteLine("Товар не найден!");
                    continue;
                }

                // Проверка на просрочку
                if (product.IsExpired())
                {
                    Console.WriteLine($"Товар {product.Name} просрочен! Продажа невозможна.");
                    continue;
                }

                Console.Write($"Введите количество (доступно {product.Quantity}): ");
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                {
                    Console.WriteLine("Некорректное количество!");
                    continue;
                }

                bool added = customer.AddToCart(product, quantity);
                if (added)
                {
                    Console.WriteLine($"Добавлено: {product.Name} x {quantity}");
                }
                else
                {
                    Console.WriteLine("Недостаточно товара!");
                }
            }

            if (customer.GetCartItems().Count == 0)
            {
                Console.WriteLine("Корзина пуста!");
                return;
            }

            customer.ShowCart();
            Console.WriteLine($"\nБаланс: {customer.Balance} руб.");
            Console.Write("Подтвердить покупку? (да/нет): ");

            if (Console.ReadLine().ToLower() == "да")
            {
                decimal totalBefore = customer.GetCartTotal();

                if (customer.Checkout())
                {
                    Console.WriteLine("Покупка успешно оформлена!");

                    // Фиксируем продажу в статистике
                    manager.RecordSale(totalBefore);

                    Console.WriteLine("\n=== ЧЕК ===");
                    Console.WriteLine($"Сумма покупки: {totalBefore} руб.");
                    Console.WriteLine($"Остаток на балансе: {customer.Balance} руб.");

                    // Показываем обновленные остатки товаров
                    Console.WriteLine("\nОбновленные остатки товаров:");
                    ShowProductsByCategory();
                }
                else
                {
                    Console.WriteLine("Недостаточно средств на балансе!");
                }
            }

            customer.ClearCart();
        }

        public void ShowStoreStats()
        {
            Console.WriteLine("=== СТАТИСТИКА МАГАЗИНА ===");
            Console.WriteLine($"Общая выручка: {manager.GetDailyRevenue()} руб.");
            Console.WriteLine($"Зарегистрировано покупателей: {manager.GetCustomerCount()}");

            Console.WriteLine("\nТовары с низким остатком (< 10):");
            var lowStock = manager.GetAllProducts().Where(p => p.Quantity < 10 && !p.IsExpired());
            foreach (var product in lowStock)
            {
                Console.WriteLine($"  {product.Name}: {product.Quantity} шт.");
            }

            Console.WriteLine("\nПросроченные товары:");
            var expired = manager.GetAllProducts().Where(p => p.IsExpired());
            foreach (var product in expired)
            {
                Console.WriteLine($"  {product.Name} - годен до: {product.ExpiryDate:dd.MM.yyyy}");
            }
        }

        public void ShowMainMenu()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== МАГАЗИН 'У ДОМА' ===");
                Console.WriteLine("1. Посмотреть товары");
                Console.WriteLine("2. Сделать покупку");
                Console.WriteLine("3. Статистика магазина");
                Console.WriteLine("4. Пополнить баланс");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowProductsByCategory(); break;
                    case "2": ProcessPurchase(); break;
                    case "3": ShowStoreStats(); break;
                    case "4": ProcessBalanceTopUp(); break;
                    case "5": running = false; break;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }

                if (running)
                {
                    Console.WriteLine("\nНажмите Enter...");
                    Console.ReadLine();
                }
            }
        }

        private void ProcessBalanceTopUp()
        {
            Console.WriteLine("=== ПОПОЛНЕНИЕ БАЛАНСА ===");
            Console.Write("Введите номер телефона: ");
            string phone = Console.ReadLine();

            Customer customer = manager.FindCustomerByPhone(phone);
            if (customer != null)
            {
                Console.Write("Введите сумму: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    customer.TopUpBalance(amount);
                    Console.WriteLine($"Баланс пополнен на {amount} руб.");
                }
            }
            else
            {
                Console.WriteLine("Покупатель не найден!");
            }
        }
    }
}