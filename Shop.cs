class Shop
{
    public List<Product> Products = new List<Product>();

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public void RemoveProduct(Product product)
    {
        Products.Remove(product);
    }

    public void PrintProductList()
    {
        foreach (Product product in Products)
        {
            product.PrintInfo();
        }
    }
}