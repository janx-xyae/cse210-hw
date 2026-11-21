using System;

class Program
{
    static void Main(string[] args)
    {
        // --- ORDER 1: Customer in the USA ---
        Address address1 = new Address("9030 Suzan Cr", "Marietta", "GA", "USA");
        Customer customer1 = new Customer("Hannah R", address1);
        
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", "WM-101", 25.50, 2));
        order1.AddProduct(new Product("Mechanical Keyboard", "MK-204", 79.99, 1));
        order1.AddProduct(new Product("USB-C Cable", "UC-309", 9.99, 3));

        DisplayOrderDetails(1, order1);

        Console.WriteLine("\n========================================\n");

        // --- ORDER 2: Customer outside the USA, Mexico---
        Address address2 = new Address("El Vergel 75, 501", "Morelia", "Michoacan", "Mexico");
        Customer customer2 = new Customer("Esme Ramirez", address2);

        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Magnifying Glass", "MG-500", 18.00, 1));
        order2.AddProduct(new Product("Leather Journal", "LJ-812", 22.50, 2));

        DisplayOrderDetails(2, order2);
    }

    static void DisplayOrderDetails(int orderNumber, Order order)
    {
        Console.WriteLine($"* ORDER #{orderNumber} *\n");
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"TOTAL PRICE: ${order.CalculateTotalCost():0.00}");
    }
}