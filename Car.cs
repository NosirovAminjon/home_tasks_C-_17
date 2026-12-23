class Car : Product
{
    public string Model;

    public Car(string name, double price, string model)
        : base(name, price)
    {
        Model = model;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"Car: {Name}, Model: {Model}, Price: {Price}");
    }
}