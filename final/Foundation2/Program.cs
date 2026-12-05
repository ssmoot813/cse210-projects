using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("245 S Center St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Emily Carter", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", "WM-1042", 24.99, 2));
        order1.AddProduct(new Product("USB-C Charging Cable", "UC-2210", 9.50, 3));
        order1.AddProduct(new Product("Laptop Stand", "LS-3307", 39.95, 1));

        Address address2 = new Address("88 Maple Avenue", "Toronto", "Ontario", "Canada");
        Customer customer2 = new Customer("Liam Thompson", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Mechanical Keyboard", "MK-4501", 79.99, 1));
        order2.AddProduct(new Product("Desk Mat", "DM-1120", 15.00, 2));

        List<Order> orders = new List<Order> { order1, order2 };

        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"========== ORDER {orderNumber} ==========");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Shipping: ${order.GetShippingCost():0.00}");
            Console.WriteLine($"Total Price: ${order.GetTotalPrice():0.00}");
            Console.WriteLine();
            orderNumber++;
        }
    }
}
