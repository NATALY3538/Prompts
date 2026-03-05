using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for creating a new sale.
/// Orchestrates stock validation and persistence.
/// </summary>
public sealed class CreateSaleUseCaseImpl(
    ISaleRepository saleRepository, 
    IProductRepository productRepository, 
    IUpdateProductStockUseCase updateStockUseCase) : ICreateSaleUseCase
{
    private readonly ISaleRepository _saleRepository = saleRepository;
    private readonly IProductRepository _productRepository = productRepository;
    private readonly IUpdateProductStockUseCase _updateStockUseCase = updateStockUseCase;

    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sale);

        if (sale.Details.Count == 0)
        {
            throw new InvalidOperationException("Cannot create a sale without details.");
        }

        // Validate stock for each item
        foreach (var detail in sale.Details)
        {
            var product = await _productRepository.GetByIdAsync(detail.Product.ProductID, cancellationToken);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {detail.Product.ProductID} not found.");
            }

            if (product.Stock < detail.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'. Available: {product.Stock}, Requested: {detail.Quantity}");
            }
        }

        // Persist sale
        var persistedSale = await _saleRepository.AddAsync(sale, cancellationToken);

        // Update stock for each product using the specialized Use Case
        foreach (var detail in sale.Details)
        {
            var product = await _productRepository.GetByIdAsync(detail.Product.ProductID, cancellationToken);
            if (product != null)
            {
                int newStock = product.Stock - detail.Quantity;
                await _updateStockUseCase.ExecuteAsync(product.ProductID, newStock, cancellationToken);
            }
        }

        return persistedSale;
    }
}
