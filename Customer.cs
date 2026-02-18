using System;
using System.Collections.Generic;
using System.Linq;

namespace GroceryStore
{
    // Класс представляет покупателя магазина
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public decimal Balance { get; private set; }

        private ShoppingCart cart = new ShoppingCart();
        private List<Purchase> purchaseHistory = new List<Purchase>();

        public class Purchase
        {
            public DateTime Date { get; set; }
            public decimal Amount { get; set; }
            public Dictionary<string, int> Items { get; set; } = new Dictionary<string, int>();
        }

        public Customer(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
            Balance = 0;
        }

        public bool AddToCart(Product product, int quantity) => cart.AddItem(product, quantity);

        // Оформление покупки (СПИСЫВАЕМ ТОВАРЫ СО СКЛАДА)
        public bool Checkout()
        {
            decimal total = cart.CalculateTotal();

            if (Balance >= total)
            {
                Balance -= total;

                // СПИСЫВАЕМ КАЖДЫЙ ТОВАР СО СКЛАДА
                var itemsToBuy = new Dictionary<Product, int>(cart.GetItems());
                foreach (var item in itemsToBuy)
                {
                    item.Key.Sell(item.Value);
                }

                Purchase purchase = new Purchase
                {
                    Date = DateTime.Now,
                    Amount = total
                };

                foreach (var item in itemsToBuy)
                    purchase.Items.Add(item.Key.Name, item.Value);

                purchaseHistory.Add(purchase);
                cart.Clear();
                return true;
            }

            return false;
        }

        public void TopUpBalance(decimal amount)
        {
            if (amount > 0) Balance += amount;
        }

        public void ShowCustomerInfo()
        {
            Console.WriteLine($"Покупатель: {Name}");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Баланс: {Balance} руб.");
            Console.WriteLine($"История покупок: {purchaseHistory.Count} чеков");

            if (purchaseHistory.Count > 0)
            {
                Console.WriteLine("\nПоследние покупки:");
                var recent = purchaseHistory.OrderByDescending(p => p.Date).Take(3);
                foreach (var purchase in recent)
                    Console.WriteLine($"  {purchase.Date:dd.MM.yyyy HH:mm} - {purchase.Amount} руб.");
            }
        }

        public ShoppingCart GetCart() => cart;
        public Dictionary<Product, int> GetCartItems() => cart.GetItems();
        public void ShowCart() => cart.ShowCart();
        public void ClearCart() => cart.Clear();
        public decimal GetCartTotal() => cart.CalculateTotal();
        public List<Purchase> GetPurchaseHistory() => purchaseHistory;
    }
}