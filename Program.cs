using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using utmmarket.Infrastructure;
using utmmarket.Application;
using utmmarket.Core.UseCases;

// Configuración del Host con soporte para Secretos y Entorno
var builder = Host.CreateApplicationBuilder(args);

// Configuración de Servicios
builder.Services.AddInfrastructureServices();
builder.Services.AddApplicationServices();

using var host = builder.Build();

bool exit = false;

while (!exit)
{
    Console.Clear();
    Console.WriteLine("""
    =================================================
       _   _ _____ __  __ __  __    _    ____  _  _______ _____ 
      | | | |_   _|  \/  |  \/  |  / \  |  _ \| |/ / ____|_   _|
      | | | | | | | |\/| | |\/| | / _ \ | |_) | ' /|  _|   | |  
      | |_| | | | | |  | | |  | |/ ___ \|  _ <| . \| |___  | |  
       \___/  |_| |_|  |_|_|  |_/_/   \_\_| \_\_|\_\_____| |_|  
                                                                
    =================================================
    SISTEMA DE GESTIÃ“N - UTM MARKET 2025
    =================================================
    1. Consultar todos los productos
    2. Consultar producto por ID
    3. Registrar nuevo producto
    4. Consultar todos los clientes
    5. Consultar cliente por ID
    6. Registrar nuevo cliente
    7. Alerta de Stock Bajo
    8. Consultar ventas por fecha
    9. Registrar Venta
    10. Salir
    =================================================
    """);

    var option = ConsoleUiHelper.ReadString("Seleccione una opciÃ³n");

    using var scope = host.Services.CreateScope();
    var services = scope.ServiceProvider;

    try
    {
        switch (option)
        {
            case "1":
                await ListAllProducts(services.GetRequiredService<IGetAllProductsUseCase>());
                break;
            case "2":
                await GetProductById(services.GetRequiredService<IGetProductByIdUseCase>());
                break;
            case "3":
                await RegisterProduct(services.GetRequiredService<ICreateProductUseCase>());
                break;
            case "4":
                await ListAllClients(services.GetRequiredService<IGetAllClientsUseCase>());
                break;
            case "5":
                await GetClientById(services.GetRequiredService<IGetClientByIdUseCase>());
                break;
            case "6":
                await RegisterClient(services.GetRequiredService<ICreateClientUseCase>());
                break;
            case "7":
                await ShowLowStockAlert(services.GetRequiredService<ILowStockAlertUseCase>());
                break;
            case "8":
                await ListSalesByDate(services.GetRequiredService<IFetchSalesByFilterUseCase>());
                break;
            case "9":
                await RegisterSale(
                    services.GetRequiredService<ICreateSaleUseCase>(),
                    services.GetRequiredService<IGetAllProductsUseCase>());
                break;
            case "10":
                exit = true;
                break;
            default:
                Console.WriteLine("OpciÃ³n invÃ¡lida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    if (!exit)
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}

async Task ListAllProducts(IGetAllProductsUseCase useCase)
{
    Console.WriteLine("\n--- LISTADO DE PRODUCTOS ---");
    await foreach (var product in useCase.ExecuteAsync())
    {
        Console.WriteLine(product);
    }
}

async Task GetProductById(IGetProductByIdUseCase useCase)
{
    var id = ConsoleUiHelper.ReadInt("Ingrese ID del producto");
    var product = await useCase.ExecuteAsync(id);
    Console.WriteLine(product?.ToString() ?? "Producto no encontrado.");
}

async Task RegisterProduct(ICreateProductUseCase useCase)
{
    var product = ConsoleUiHelper.CaptureProduct();
    var createdId = await useCase.ExecuteAsync(product);
    Console.WriteLine($"\nProducto registrado exitosamente con ID: {createdId}");
}

async Task ListAllClients(IGetAllClientsUseCase useCase)
{
    Console.WriteLine("\n--- LISTADO DE CLIENTES ---");
    await foreach (var client in useCase.ExecuteAsync())
    {
        Console.WriteLine(client);
    }
}

async Task GetClientById(IGetClientByIdUseCase useCase)
{
    var id = ConsoleUiHelper.ReadInt("Ingrese ID del cliente");
    var client = await useCase.ExecuteAsync(id);
    Console.WriteLine(client?.ToString() ?? "Cliente no encontrado.");
}

async Task RegisterClient(ICreateClientUseCase useCase)
{
    var client = ConsoleUiHelper.CaptureClient();
    var created = await useCase.ExecuteAsync(client);
    Console.WriteLine($"\nCliente registrado exitosamente con ID: {created.ClientID}");
}

async Task ShowLowStockAlert(ILowStockAlertUseCase useCase)
{
    var threshold = ConsoleUiHelper.ReadInt("Ingrese el umbral de stock bajo");
    Console.WriteLine($"\n--- PRODUCTOS CON STOCK <= {threshold} ---");
    
    bool found = false;
    await foreach (var product in useCase.ExecuteAsync(threshold))
    {
        Console.WriteLine(product);
        found = true;
    }

    if (!found)
    {
        Console.WriteLine("No se encontraron productos con stock bajo.");
    }
}

async Task ListSalesByDate(IFetchSalesByFilterUseCase useCase)
{
    Console.WriteLine("\n--- CONSULTAR VENTAS ---");
    Console.WriteLine("1. Buscar por Fecha de Venta");
    Console.WriteLine("2. Buscar por Fechas de Registro (Detalle)");
    var subOption = ConsoleUiHelper.ReadString("Seleccione el tipo de búsqueda");

    var filter = new utmmarket.Core.Repositories.SaleFilter();

    if (subOption == "1")
    {
        string startStr = ConsoleUiHelper.ReadString("Ingrese fecha inicio venta (yyyy-MM-dd) [Opcional]");
        if (DateTime.TryParse(startStr, out DateTime sDate)) filter = filter with { StartDate = sDate };

        string endStr = ConsoleUiHelper.ReadString("Ingrese fecha fin venta (yyyy-MM-dd) [Opcional]");
        if (DateTime.TryParse(endStr, out DateTime eDate)) filter = filter with { EndDate = eDate };
    }
    else if (subOption == "2")
    {
        string startStr = ConsoleUiHelper.ReadString("Ingrese fecha inicio registro (yyyy-MM-dd) [Opcional]");
        if (DateTime.TryParse(startStr, out DateTime rsDate)) filter = filter with { RegistrationStartDate = rsDate };

        string endStr = ConsoleUiHelper.ReadString("Ingrese fecha fin registro (yyyy-MM-dd) [Opcional]");
        if (DateTime.TryParse(endStr, out DateTime reDate)) filter = filter with { RegistrationEndDate = reDate };
    }
    else
    {
        Console.WriteLine("Opción no válida.");
        return;
    }

    var sales = await useCase.ExecuteAsync(filter);

    Console.WriteLine("\n{0,-15} | {1,-20} | {2,12}", "Folio", "Fecha", "Monto Total");
    Console.WriteLine(new string('-', 52));

    bool found = false;
    foreach (var sale in sales)
    {
        Console.WriteLine("{0,-15} | {1,-20:yyyy-MM-dd HH:mm} | {2,12:C}", sale.Folio, sale.SaleDate, sale.TotalSale);
        found = true;
    }

    if (!found)
    {
        Console.WriteLine("No se encontraron ventas en el rango especificado.");
    }
}

async Task RegisterSale(ICreateSaleUseCase createSaleUseCase, IGetAllProductsUseCase getAllProductsUseCase)
{
    var products = new List<utmmarket.Core.Entities.Product>();
    await foreach (var product in getAllProductsUseCase.ExecuteAsync())
    {
        products.Add(product);
    }

    var sale = ConsoleUiHelper.CaptureSale(products);
    
    if (sale.Details.Count == 0)
    {
        Console.WriteLine("Venta cancelada (sin artÃ­culos).");
        return;
    }

    try
    {
        var createdSale = await createSaleUseCase.ExecuteAsync(sale);
        Console.WriteLine($"\nVenta registrada exitosamente con Folio: {createdSale.Folio}");
        Console.WriteLine($"Total: {createdSale.TotalSale:C}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError al registrar la venta: {ex.Message}");
    }
}
