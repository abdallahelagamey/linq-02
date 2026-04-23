using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    public static void Main()
    {
        var products = new List<Product>
        {
            new Product { ProductID = 1, ProductName = "shay", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 10 },
            new Product { ProductID = 2, ProductName = "ahwa", Category = "Beverages", UnitPrice = 19.00m, UnitsInStock = 17 },
            new Product { ProductID = 3, ProductName = "felfel aswd ", Category = "Condiments", UnitPrice = 10.00m, UnitsInStock = 13 },
            new Product { ProductID = 18, ProductName = "ganbary", Category = "Seafood", UnitPrice = 62.50m, UnitsInStock = 42 },
            new Product { ProductID = 30, ProductName = "Ice coffee", Category = "Beverages", UnitPrice = 46.00m, UnitsInStock = 0 }
        };

        var customers = new List<Customer>
        {
            new Customer { CustomerID = "001", CompanyName = "nawara group", Country = "egypt", Orders = new List<Order> { new Order { Total = 1000 } } },
            new Customer { CustomerID = "002", CompanyName = "palm", Country = "egypt", Orders = new List<Order> { new Order { Total = 2000 } } }
        };

        var top3Expensive = products.OrderByDescending(p => p.UnitPrice).Take(3);
        var productPage2 = products.Skip(5).Take(5);
        var cheapProductsList = products.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
        var allSeafoodInStock = products.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

        int[] ids = { 3, 9, 13, 18 };
        var containsNine = ids.Contains(9);

        var categoryCounts = products.GroupBy(p => p.Category).Select(g => new { Category = g.Key, Count = g.Count() });
        var categoryProductNames = products.GroupBy(p => p.Category, p => p.ProductName);
        var largeCategories = products.GroupBy(p => p.Category).Where(g => g.Count() > 3).Select(g => g.Key);

        var customerOrdersByCountry = from c in customers
             group c by c.Country into g
             select new
             {
             Country = g.Key,
             Count = g.Count(),
             TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
             };

        var totalInventory = products.Sum(p => p.UnitsInStock);
        var minPrice = products.Min(p => p.UnitPrice);
        var maxPrice = products.Max(p => p.UnitPrice);
        var uniqueCategories = products.Select(p => p.Category).Distinct();

        int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
        int[] setB = { 3, 6, 9, 12, 15, 13 };
        var setDifference = setA.Except(setB);

        string[] list1 = { "masr", "almanya", "america", "aspanya" };
        string[] list2 = { "france", "enngeltera", "Italy" };
        var countryDifference = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

        var productLookup = products.ToDictionary(p => p.ProductID);
        var foundProduct18 = productLookup[18];

        var expensiveFirst = products.First(p => p.UnitPrice > 50);
        var expensiveOrNull = products.FirstOrDefault(p => p.UnitPrice > 500);
        var timesTable7 = Enumerable.Range(1, 12).Select(i => i * 7);
        var evenNumbersInRange = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

        var combinedNames = products.Take(3).Select(p => p.ProductName)
                            .Concat(customers.Take(3).Select(c => c.CompanyName));

        var productCustomerPairs = products.Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

        foreach (var p in top3Expensive) Console.WriteLine(p.ProductName);
        foreach (var group in categoryCounts) Console.WriteLine($"{group.Category}: {group.Count}");
        Console.WriteLine($"Total Stock: {totalInventory}");
        Console.WriteLine($"Min: {minPrice}, Max: {maxPrice}");
        foreach (var n in evenNumbersInRange) Console.Write(n + " ");
    }
}

public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public string Category { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }
}

public class Customer
{
    public string CustomerID { get; set; }
    public string CompanyName { get; set; }
    public string Country { get; set; }
    public List<Order> Orders { get; set; } = new List<Order>();
}

public class Order
{
    public int OrderID { get; set; }
    public decimal Total { get; set; }
}