public enum WineType
{
    Red,
    White
}

// Updated Wine class with WineType property
public class Wine
{
    public decimal Price;
    public int Year;
    public WineType Type;  // Added property for wine type

    // Constructor with only price (defaults to Red wine type)
    public Wine(decimal price) : this(price, DateTime.Now.Year, WineType.Red) { }

    // Constructor with price and year (defaults to Red wine type)
    public Wine(decimal price, int year) : this(price, year, WineType.Red) { }

    // Full constructor with price, year, and type
    public Wine(decimal price, int year, WineType type)
    {
        Price = price;
        Year = year;
        Type = type;
    }

    // Optional: Override ToString for better display
    public override string ToString()
    {
        return $"{Type} Wine - Year: {Year}, Price: ${Price:F2}";
    }
}

class Program
{
    static void Main()
    {
        Wine wine1 = new Wine(29.99m);
        Console.WriteLine(wine1);

        Wine wine2 = new Wine(45.50m, 2018);
        Console.WriteLine(wine2);

        Wine wine3 = new Wine(89.99m, 2015, WineType.White);
        Console.WriteLine(wine3);
    }
}