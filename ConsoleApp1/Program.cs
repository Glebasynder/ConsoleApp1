using System;
using System.Collections.Generic;
using System.Linq;
namespace ConsoleApp1;

class Program
{
    private static VendingMachine machine = new VendingMachine();
    private static decimal customerBalance = 0;
    
    static void Main(string[] args)
    {
        InitializeMachine();
        
        while (true)
        {
            Console.Clear();
            ShowMainMenu();
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1": ShowProducts(); break;
                case "2": InsertCoins(); break;
                case "3": PurchaseProduct(); break;
                case "4": ReturnMoney(); break;
                case "5": AdminMode(); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор!"); break;
            }
            
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
    
    static void InitializeMachine()
    {
        machine.Products.AddRange(new[]
        {
            new Product { Id = 1, Name = "Кола", Price = 80, Quantity = 10 },
            new Product { Id = 2, Name = "Чипсы", Price = 60, Quantity = 8 },
            new Product { Id = 3, Name = "Вафля", Price = 45, Quantity = 15 },
            new Product { Id = 4, Name = "Вода", Price = 35, Quantity = 20 },
            new Product { Id = 5, Name = "Adrenaline", Price = 120, Quantity = 6 },
            new Product { Id = 6, Name = "Вонючий носок", Price = 1000, Quantity = 5 }
        });
        
        machine.Coins.AddRange(new[]
        {
            new Coin { Denomination = 1, Count = 100 },
            new Coin { Denomination = 2, Count = 100 },
            new Coin { Denomination = 5, Count = 50 },
            new Coin { Denomination = 10, Count = 50 },
            new Coin { Denomination = 50, Count = 50 }, 
            new Coin { Denomination = 100, Count = 50 }
        });
    }
    
    static void ShowMainMenu()
    {
        Console.WriteLine("=== ВЕНДИНГОВЫЙ АВТОМАТ ===");
        Console.WriteLine($"Ваш баланс: {customerBalance} руб.");
        Console.WriteLine("1. Просмотреть товары");
        Console.WriteLine("2. Вставить монеты");
        Console.WriteLine("3. Купить товар");
        Console.WriteLine("4. Вернуть деньги");
        Console.WriteLine("5. Режим администратора");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }
    
    static void ShowProducts()
    {
        Console.WriteLine("\n=== ДОСТУПНЫЕ ТОВАРЫ ===");
        foreach (var product in machine.Products)
        {
            var status = product.Quantity > 0 ? "В наличии" : "Нет в наличии";
            Console.WriteLine($"{product.Id}. {product.Name} - {product.Price} руб. ({product.Quantity} шт.) - {status}");
        }
    }
    
    static void InsertCoins()
    {
        Console.WriteLine("\n=== ВСТАВКА МОНЕТ ===");
        Console.WriteLine("Доступные номиналы: 1, 2, 5, 10, 50, 100 руб.");
        Console.Write("Введите номинал монеты: ");
        
        if (decimal.TryParse(Console.ReadLine(), out decimal denomination))
        {
            if (denomination == 1 || denomination == 2 || denomination == 5 || denomination == 10 || denomination == 50 || denomination == 100)
            {
                customerBalance += denomination;
                Console.WriteLine($"Монета {denomination} руб. принята. Баланс: {customerBalance} руб.");
                
                var coin = machine.Coins.FirstOrDefault(c => c.Denomination == denomination);
                if (coin != null) coin.Count++;
            }
            else
            {
                Console.WriteLine("Автомат не принимает монеты такого номинала!");
            }
        }
        else
        {
            Console.WriteLine("Неверный формат номинала!");
        }
    }
    
    static void PurchaseProduct()
    {
        ShowProducts();
        Console.Write("\nВведите ID товара для покупки: ");
        
        if (int.TryParse(Console.ReadLine(), out int productId))
        {
            var product = machine.Products.FirstOrDefault(p => p.Id == productId);
            
            if (product == null)
            {
                Console.WriteLine("Товар не найден!");
                return;
            }
            
            if (product.Quantity == 0)
            {
                Console.WriteLine("Товар закончился!");
                return;
            }
            
            if (customerBalance < product.Price)
            {
                Console.WriteLine($"Недостаточно средств! Нужно {product.Price} руб., у вас {customerBalance} руб.");
                return;
            }
            
            product.Quantity--;
            var change = customerBalance - product.Price;
            customerBalance = 0;
            machine.CurrentBalance += product.Price;
            
            Console.WriteLine($"Вы купили: {product.Name}");
            
            if (change > 0)
            {
                GiveChange(change);
            }
        }
        else
        {
            Console.WriteLine("Неверный формат ID!");
        }
    }
    
    static void GiveChange(decimal change)
    {
        Console.WriteLine($"Ваша сдача: {change} руб.");
        
        var remainingChange = change;
        
        foreach (var coin in machine.Coins.OrderByDescending(c => c.Denomination))
        {
            if (remainingChange <= 0) break;
            
            int coinsNeeded = (int)(remainingChange / coin.Denomination);
            int coinsToGive = Math.Min(coinsNeeded, coin.Count);
            
            if (coinsToGive > 0)
            {
                coin.Count -= coinsToGive;
                remainingChange -= coinsToGive * coin.Denomination;
                Console.WriteLine($"Монет {coin.Denomination} руб.: {coinsToGive} шт.");
            }
        }
        
        if (remainingChange > 0)
        {
            Console.WriteLine($"ВНИМАНИЕ: Не удалось выдать полную сдачу! Остаток: {remainingChange} руб.");
        }
    }
    
    static void ReturnMoney()
    {
        if (customerBalance > 0)
        {
            Console.WriteLine($"Возвращено: {customerBalance} руб.");
            GiveChange(customerBalance);
            customerBalance = 0;
        }
        else
        {
            Console.WriteLine("Нет денег для возврата!");
        }
    }
    
    static void AdminMode()
    {
        Console.Write("Введите пароль администратора: ");
        if (Console.ReadLine() != "globus")
        {
            Console.WriteLine("Неверный пароль!");
            return;
        }
        
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== РЕЖИМ АДМИНИСТРАТОРА ===");
            Console.WriteLine($"Общая выручка: {machine.CurrentBalance} руб.");
            Console.WriteLine("1. Пополнить товары");
            Console.WriteLine("2. Пополнить монеты");
            Console.WriteLine("3. Собрать выручку");
            Console.WriteLine("4. Статистика");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");
            
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1": RestockProducts(); break;
                case "2": RestockCoins(); break;
                case "3": CollectRevenue(); break;
                case "4": ShowStatistics(); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор!"); break;
            }
            
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
    
    static void RestockProducts()
    {
        ShowProducts();
        Console.Write("Введите ID товара для пополнения: ");
        
        if (int.TryParse(Console.ReadLine(), out int productId))
        {
            var product = machine.Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                Console.Write($"Сколько добавить к {product.Name} (текущее количество: {product.Quantity}): ");
                if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                {
                    product.Quantity += quantity;
                    Console.WriteLine($"Товар пополнен! Новое количество: {product.Quantity}");
                }
            }
        }
    }
    
    static void RestockCoins()
    {
        Console.WriteLine("\n=== ПОПОЛНЕНИЕ МОНЕТ ===");
        foreach (var coin in machine.Coins)
        {
            Console.Write($"Монеты {coin.Denomination} руб. (текущее количество: {coin.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int quantity) && quantity >= 0)
            {
                coin.Count += quantity;
            }
        }
    }
    
    static void CollectRevenue()
    {
        Console.WriteLine($"Собрано выручки: {machine.CurrentBalance} руб.");
        machine.CurrentBalance = 0;
    }
    
    static void ShowStatistics()
    {
        Console.WriteLine("\n=== СТАТИСТИКА ===");
        Console.WriteLine($"Общая выручка: {machine.CurrentBalance} руб.");
        Console.WriteLine("\nОстатки товаров:");
        foreach (var product in machine.Products)
        {
            Console.WriteLine($"{product.Name}: {product.Quantity} шт.");
        }
        Console.WriteLine("\nМонеты в автомате:");
        foreach (var coin in machine.Coins)
        {
            Console.WriteLine($"{coin.Denomination} руб.: {coin.Count} шт.");
        }
    }
}