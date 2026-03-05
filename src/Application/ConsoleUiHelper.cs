using utmmarket.Core.Entities;

namespace utmmarket.Application;

/// <summary>
/// Clase de soporte para la interacciÃ³n con el usuario vÃ­a consola.
/// </summary>
public static class ConsoleUiHelper
{
    public static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            Console.WriteLine("Error: El valor no puede estar vacÃ­o.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (decimal.TryParse(Console.ReadLine(), out var result) && result >= 0) return result;
            Console.WriteLine("Error: Ingrese un nÃºmero decimal vÃ¡lido y positivo.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out var result) && result >= 0) return result;
            Console.WriteLine("Error: Ingrese un nÃºmero entero vÃ¡lido y positivo.");
        }
    }

    public static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (S/N): ");
            var input = Console.ReadLine()?.ToUpper();
            if (input == "S") return true;
            if (input == "N") return false;
            Console.WriteLine("Error: Ingrese 'S' para SÃ­ o 'N' para No.");
        }
    }

    public static Product CaptureProduct()
    {
        Console.WriteLine("\n--- Registro de Nuevo Producto ---");
        var name = ReadString("Nombre del Producto");
        var sku = ReadString("SKU (EAN-13)");
        var brand = ReadString("Marca");
        var price = ReadDecimal("Precio Unitario");
        var stock = ReadInt("Stock Inicial");
        return new Product(0, name, sku, brand, price, stock);
    }

    public static Client CaptureClient()
    {
        Console.WriteLine("\n--- Registro de Nuevo Cliente ---");
        var fullName = ReadString("Nombre Completo");
        var email = ReadString("Correo ElectrÃ³nico");
        var isActive = ReadBool("Â¿EstÃ¡ Activo?");
        return new Client(0, fullName, email, isActive);
    }

    public static Sale CaptureSale(IEnumerable<Product> availableProducts)
    {
        Console.WriteLine("\n--- Registrar Nueva Venta ---");
        var folio = $"VEN-{DateTime.Now:yyyyMMddHHmmss}";
        var sale = new Sale(0, folio);

        bool addingItems = true;
        while (addingItems)
        {
            Console.WriteLine("\nPRODUCTOS DISPONIBLES:");
            foreach (var p in availableProducts)
            {
                Console.WriteLine($"ID: {p.ProductID} | {p.Name} | Stock: {p.Stock} | Precio: {p.Price:C}");
            }

            int productId = ReadInt("Ingrese el ID del producto a vender (0 para finalizar)");
            if (productId == 0)
            {
                addingItems = false;
                continue;
            }

            var product = availableProducts.FirstOrDefault(p => p.ProductID == productId);
            if (product == null)
            {
                Console.WriteLine("Error: Producto no encontrado.");
                continue;
            }

            int quantity = ReadInt($"Cantidad para '{product.Name}'");
            if (quantity > product.Stock)
            {
                Console.WriteLine($"Error: Stock insuficiente. Disponible: {product.Stock}");
                continue;
            }

            try
            {
                sale.AddDetail(product, quantity);
                var detail = sale.Details.Last();
                
                string startStr = ReadString("Fecha Inicio Registro (yyyy-MM-dd) [Opcional]");
                if (DateTime.TryParse(startStr, out DateTime startDate)) detail.FechaInicioRegistro = startDate;

                string endStr = ReadString("Fecha Final Registro (yyyy-MM-dd) [Opcional]");
                if (DateTime.TryParse(endStr, out DateTime endDate)) detail.FechaFinalRegistro = endDate;

                Console.WriteLine("ArtÃ­culo agregado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            addingItems = ReadBool("Â¿Desea agregar otro artÃ­culo?");
        }

        return sale;
    }
}
