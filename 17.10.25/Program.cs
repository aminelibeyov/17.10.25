class Program
{
    static List<Car> cars = new List<Car>();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Yeni maşın əlavə etmək (CreateNewCar)");
            Console.WriteLine("2. Brand-a görə maşın olub olmadığını yoxla (CheckIfBrandExists)");
            Console.WriteLine("3. Bu brand adında maşın əlavə edə bilərsənmi? (CheckIfBrandEligable)");
            Console.WriteLine("4. Çıxış");
            Console.Write("Seçim edin (1-4): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateNewCar();
                    break;
                case "2":
                    CheckIfBrandExists();
                    break;
                case "3":
                    CheckIfBrandEligable();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Yanlış seçim. Yenidən cəhd edin.");
                    break;
            }
        }
    }

    static void CreateNewCar()
    {
        Console.Write("Brand: ");
        string brand = Console.ReadLine();

        Console.Write("Model: ");
        string model = Console.ReadLine();

        Console.Write("Color: ");
        string color = Console.ReadLine();

        Console.Write("Price: ");
        if (double.TryParse(Console.ReadLine(), out double price))
        {
            Car car = new Car(brand, model, color, price);
            cars.Add(car);
            Console.WriteLine("Maşın əlavə olundu!");
        }
        else
        {
            Console.WriteLine("Qiymət düzgün deyil.");
        }
    }

    static void CheckIfBrandExists()
    {
        Console.Write("Yoxlamaq istədiyiniz brand: ");
        string brand = Console.ReadLine();

        bool exists = cars.Exists(c => c.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            Console.WriteLine($"'{brand}' brand-ında maşın mövcuddur.");
        }
        else
        {
            Console.WriteLine($"'{brand}' brand-ında maşın YOXdur.");
        }
    }

    static void CheckIfBrandEligable()
    {
        Console.Write("Əlavə etmək istədiyiniz brand: ");
        string brand = Console.ReadLine();

        bool exists = cars.Exists(c => c.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            Console.WriteLine($"'{brand}' brand-ı artıq mövcuddur. Eyni brand əlavə oluna BİLƏRMƏZ.");
        }
        else
        {
            Console.WriteLine($"'{brand}' brand-ı əlavə edilə bilər.");
        }
    }
}

class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public string Color { get; set; }
    public double Price { get; set; }

    public Car(string brand, string model, string color, double price)
    {
        Brand = brand;
        Model = model;
        Color = color;
        Price = price;
    }
}
}