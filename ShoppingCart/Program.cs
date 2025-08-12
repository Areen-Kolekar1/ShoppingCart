namespace ShoppingCart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Product catalog
            Product prodA = new Product(101, "Desktop PC", 50000, 10);
            Product prodB = new Product(102, "Notebook", 60000, 5);
            Product prodC = new Product(103, "Smartphone", 20000, 5);
            Product prodD = new Product(104, "Inkjet Printer", 15000, 2);

            // Line items for order 1
            CartItem cartItem1 = new CartItem(1, 2, prodA);
            CartItem cartItem2 = new CartItem(2, 1, prodB);
            CartItem cartItem3 = new CartItem(3, 1, prodC);
            CartItem cartItem4 = new CartItem(4, 2, prodD);

            Purchase firstOrder = new Purchase(5001, DateTime.Now);
            firstOrder.InsertItem(cartItem1);
            firstOrder.InsertItem(cartItem2);
            firstOrder.InsertItem(cartItem3);
            firstOrder.InsertItem(cartItem4);

            // Line items for order 2
            Purchase secondOrder = new Purchase(5002, DateTime.Now);
            secondOrder.InsertItem(cartItem2);
            secondOrder.InsertItem(cartItem3);

            Shopper buyer = new Shopper(301, "Arjun");
            buyer.RegisterOrder(firstOrder);
            buyer.RegisterOrder(secondOrder);

            Console.WriteLine("=== Order 1 Details ===");
            foreach (var entry in firstOrder.ProductList)
            {
                Console.WriteLine($"Item: {entry.ItemDetails.Name}, Qty: {entry.Quantity}, " +
                                  $"Price(after discount): {entry.ItemDetails.GetDiscountPrice()}, " +
                                  $"Line Total: {entry.CalculateLineCost()}");
            }
            Console.WriteLine($"Order 1 Total Amount: {firstOrder.GetTotalPrice()}");

            Console.WriteLine("\n=== Order 2 Details ===");
            foreach (var entry in secondOrder.ProductList)
            {
                Console.WriteLine($"Item: {entry.ItemDetails.Name}, Qty: {entry.Quantity}, " +
                                  $"Price(after discount): {entry.ItemDetails.GetDiscountPrice()}, " +
                                  $"Line Total: {entry.CalculateLineCost()}");
            }
            Console.WriteLine($"Order 2 Total Amount: {secondOrder.GetTotalPrice()}");
        }
    }


}
  
