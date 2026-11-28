using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: USA customer
        Address address1 = new Address("123 Maple Street", "Provo", "UT", "USA");
        Customer customer1 = new Customer("Emily Carter", address1);

        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", "WM-100", 19.99, 2));
        order1.AddProduct(new Product("USB-C Cable", "UC-220", 8.50, 3));
        order1.AddProduct(new Product("Laptop Stand", "LS-315", 34.00, 1));

        // Order 2: International customer
        Address address2 = new Address("45 Nelson Mandela Drive", "Johannesburg", "Gauteng", "South Africa");
        Customer customer2 = new Customer("Thabo Mokoena", address2);

        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Mechanical Keyboard", "MK-450", 79.99, 1));
        order2.AddProduct(new Product("Webcam", "WC-600", 45.00, 2));

        DisplayOrder(order1);
        DisplayOrder(order2);
    }

    static void DisplayOrder(Order order)
    {
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order.GetTotalPrice():F2}");
        Console.WriteLine("----------------------------------------\n");
    }
}