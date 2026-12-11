using System;
using System.Collections.Generic;
using System.Linq;
using ECommerceSalesAnalytics.Models;
namespace ECommerceSalesAnalytics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // STEP 1: Sample Data
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            // STEP 2: Display All Orders
            Console.WriteLine("ALL CUSTOMER ORDERS");
            Console.WriteLine(string.Join("\n",
                orders.Select(o =>
                $"Order: {o.OrderId} | Customer: {o.CustomerName} | Category: {o.Category} | Amount: Rs.{o.TotalAmount} | Delivered: {o.IsDelivered}")));

            // STEP 3: Find Delivered Orders
            var deliveredOrders = orders.Where(o => o.IsDelivered);
            Console.WriteLine("\nDELIVERED ORDERS");
            Console.WriteLine(string.Join("\n",
                deliveredOrders.Select(o =>
                $"{o.OrderId} - {o.CustomerName} - Rs.{o.TotalAmount}")));

            // STEP 4: Find Pending Orders
            var pendingOrders = orders.Where(o => !o.IsDelivered);
            Console.WriteLine("\nPENDING ORDERS");
            Console.WriteLine(string.Join("\n",
                pendingOrders.Select(o =>
                $"{o.OrderId} - {o.CustomerName} - Rs.{o.TotalAmount}")));

            // STEP 5: Calculate Total Sales
            decimal totalSales = orders.Sum(o => o.TotalAmount);
            Console.WriteLine("\nTOTAL SALES");
            Console.WriteLine($"Rs.{totalSales}");

            // STEP 6: Calculate Delivered Sales
            decimal deliveredSales = orders.Where(o => o.IsDelivered).Sum(o => o.TotalAmount);
            Console.WriteLine("\nDELIVERED SALES");
            Console.WriteLine($"Rs.{deliveredSales}");

            // STEP 7: Category-wise Sales
            var categorySales = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalOrders = g.Count(),
                    Revenue = g.Sum(o => o.TotalAmount)
                });
            Console.WriteLine("\nCATEGORY-WISE SALES");
            Console.WriteLine(string.Join("\n",
                categorySales.Select(g =>
                $"{g.Category} | Orders: {g.TotalOrders} | Revenue: Rs.{g.Revenue}")));

            // STEP 8: Find Highest Value Order
            var highestOrder = orders.OrderByDescending(o => o.TotalAmount).FirstOrDefault();
            Console.WriteLine("\nHIGHEST VALUE ORDER");
            Console.WriteLine($"{highestOrder?.CustomerName} - Rs.{highestOrder?.TotalAmount}");

            // STEP 9: Calculate Average Order Value
            decimal averageOrder = orders.Average(o => o.TotalAmount);
            Console.WriteLine("\nAVERAGE ORDER VALUE");
            Console.WriteLine($"Rs.{averageOrder:F2}");
            Console.WriteLine("\nANALYTICS COMPLETED!");
        }
    }
}