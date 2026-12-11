Module 2: Modern C# & .NET

Use Case: E-Commerce Sales Analytics Engine

Question: You are building a reporting dashboard for an e-commerce platform. You have a collection of Order objects representing recent customer purchases. Using LINQ, write queries to extract specific business insights from the raw data without using traditional foreach loops or if statements.

Given Data Model: public class Order { public int OrderId { get; set; } public string CustomerName { get; set; } public string Category { get; set; } public decimal TotalAmount { get; set; } public bool IsDelivered { get; set; } }

// Sample Data List orders = new List { new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true }, new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true }, new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false }, new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true }, new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false }, new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true } };
