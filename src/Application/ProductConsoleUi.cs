using utmmarket.Core.Entities;

namespace utmmarket.Application;

/// <summary>
/// Helper class for capturing product data from the console.
/// </summary>
public static class ProductConsoleUi
{
    public static Product CaptureNewProduct()
    {
        Console.WriteLine("\n--- Register New Product ---");

        string name = ReadString("Name: ");
        string sku = ReadString("SKU: ");
        string brand = ReadString("Brand: ");
        decimal price = ReadDecimal("Price: ");
        int stock = ReadInt("Initial Stock: ");

        return new Product(0, name, sku, brand, price, stock);
    }

    public static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) return input;
            Console.WriteLine("Input cannot be empty.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= 0) return result;
            Console.WriteLine("Invalid price. Please enter a non-negative number.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result) && result >= 0) return result;
            Console.WriteLine("Invalid number. Please enter a non-negative integer.");
        }
    }
}
