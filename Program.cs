class Program
{
    static void Main(string[] args)
    {
        Inventory inventory = new Inventory();

        inventory.AddProduct(new Product(1, "Laptop", 999.99m));
        inventory.AddProduct(new Product(2, "Smartphone", 499.99m));
        inventory.AddProduct(new Product(3, "Tablet", 299.99m));

        Console.WriteLine("Current Inventory:");
        inventory.DisplayAllProducts();

        int searchId = 2;
        Product foundProduct = inventory.FindProductById(searchId);

        if (foundProduct != null)
        {
            Console.WriteLine($"\nFound Product:\n{foundProduct}");
        }
        else
        {
            Console.WriteLine($"\nProduct with ID {searchId} not found.");
        }
    }
}