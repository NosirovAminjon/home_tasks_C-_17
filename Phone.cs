class Phone : Product
{
    public string Brand;

    public Phone(string name, double price, string brand)
        : base(name, price)
    {
        Brand = brand;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"Phone: {Name}, Brand: {Brand}, Price: {Price}");
    }
}