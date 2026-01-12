public class Inventory
{
    private List<Product> products = new List<Product>();

    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public Product FindProductById(int id)
    {
        return products.FirstOrDefault(product => product.Id == id);
    }

    public void DisplayAllProducts()
    {
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
    }
}