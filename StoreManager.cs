using System;
using System.Collections.Generic;
using System.Linq;

namespace GroceryStore
{
    public class StoreManager
    {
        private List<Customer> customers = new List<Customer>();
        private List<Product> products = new List<Product>();
        private int nextCustomerId = 1;
        private decimal dailyRevenue = 0;

        public Customer RegisterCustomer(string name, string phone, decimal initialBalance)
        {
            var customer = new Customer(nextCustomerId, name, phone);
            customer.TopUpBalance(initialBalance);
            customers.Add(customer);
            nextCustomerId++;
            return customer;
        }

        public Customer FindCustomerByPhone(string phone)
        {
            return customers.FirstOrDefault(c => c.Phone == phone);
        }

        public void UpdateProductQuantity(Product product, int soldQuantity)
        {
            // Этот метод больше не нужен, так как списание происходит в Customer.Checkout()
            // Оставляем для совместимости
            product.Quantity -= soldQuantity;
            if (product.Quantity < 0) product.Quantity = 0;
        }

        public void RecordSale(decimal amount)
        {
            dailyRevenue += amount;
        }

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public decimal GetDailyRevenue()
        {
            return dailyRevenue;
        }

        public int GetCustomerCount()
        {
            return customers.Count;
        }
    }
}