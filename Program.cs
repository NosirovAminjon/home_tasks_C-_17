Shop shop = new Shop();

Phone phone1 = new Phone("iPhone 15", 900, "Apple");
Phone phone2 = new Phone("Samsung S24", 800, "Samsung");

Car car1 = new Car("BMW", 30000, "M5");
Car car2 = new Car("Mercedes", 40000, "AMG");

shop.AddProduct(phone1);
shop.AddProduct(phone2);
shop.AddProduct(car1);
shop.AddProduct(car2);

Console.WriteLine("All Products:");
shop.PrintProductList();

Console.WriteLine("Adding new product:");

Phone phone3 = new Phone("iPhone 16", 1100, "Apple");
shop.AddProduct(phone3);

shop.PrintProductList();

Console.WriteLine("Removing product:");

shop.RemoveProduct(phone1);

shop.PrintProductList();