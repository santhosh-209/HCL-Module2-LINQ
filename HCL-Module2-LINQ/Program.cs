using System;
using System.Collections.Generic;
using System.Linq;
public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}
class Program
{
    static void Main()
    {
        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };
        var delivered = orders.Where(o => o.IsDelivered);
        Console.WriteLine("Delivered Orders:");
        delivered.ToList().ForEach(o => Console.WriteLine(o.OrderId + " " + o.CustomerName));

        var highOrders = orders.Where(o => o.TotalAmount > 500);
        Console.WriteLine("\nOrders Above 500:");
        highOrders.ToList().ForEach(o => Console.WriteLine(o.CustomerName + " " + o.TotalAmount));

        var sorted = orders.OrderByDescending(o => o.TotalAmount);
        Console.WriteLine("\nSorted Orders:");
        sorted.ToList().ForEach(o => Console.WriteLine(o.CustomerName + " " + o.TotalAmount));

        decimal totalSales = orders.Sum(o => o.TotalAmount);
        Console.WriteLine("\nTotal Sales: " + totalSales);

        var groups = orders.GroupBy(o => o.Category);
        Console.WriteLine("\nOrders By Category:");
        groups.ToList().ForEach(g => Console.WriteLine(g.Key + " = " + g.Count()));

        var highest = orders.OrderByDescending(o => o.TotalAmount).First();
        Console.WriteLine("\nHighest Order:");
        Console.WriteLine(highest.CustomerName + " " + highest.TotalAmount);

        decimal average = orders.Average(o => o.TotalAmount);
        Console.WriteLine("\nAverage Order Amount: " + average);
    }
}