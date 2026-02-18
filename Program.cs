using System;

namespace GroceryStore
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ПРОДУКТОВЫЙ МАГАЗИН 'У ДОМА' ===\n");
            StoreMenu menu = new StoreMenu();
            menu.ShowMainMenu();
            Console.WriteLine("\nСпасибо за покупки! Приходите снова!");
            Console.ReadKey();
        }
    }
}