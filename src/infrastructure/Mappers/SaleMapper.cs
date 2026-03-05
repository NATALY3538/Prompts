using utmmarket.Core.Entities;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Mappers;

/// <summary>
/// Orquestador de transformaciÃ³n profunda para el agregado de Venta (Sale).
/// </summary>
public static class SaleMapper
{
    public static Sale ToDomain(this VentaEntity entity, IEnumerable<DetalleVentaEntity>? details = null, Func<int, Product>? productResolver = null)
    {
        if (entity is null) return null!;

        var status = entity.Estatus switch
        {
            1 => SaleStatus.Pending,
            2 => SaleStatus.Paid,
            3 => SaleStatus.Cancelled,
            _ => SaleStatus.Pending
        };

        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = status
        };

        if (details != null && productResolver != null)
        {
            foreach (var detail in details)
            {
                var product = productResolver(detail.ProductoID);
                sale.AddDetail(product, detail.Cantidad);
                
                // Set the new date fields in the domain object
                var addedDetail = sale.Details.Last();
                addedDetail.FechaInicioRegistro = detail.FechaInicioRegistro;
                addedDetail.FechaFinalRegistro = detail.FechaFinalRegistro;
            }
        }

        return sale;
    }

    public static VentaEntity ToEntity(this Sale sale)
    {
        if (sale is null) return null!;

        return new VentaEntity(sale.SaleID, sale.Folio)
        {
            FechaVenta = sale.SaleDate,
            Estatus = (byte)(sale.Status switch
            {
                SaleStatus.Pending => 1,
                SaleStatus.Paid => 2,
                SaleStatus.Cancelled => 3,
                SaleStatus.Delivered => 2,
                _ => 1
            }),
            TotalVenta = sale.TotalSale,
            TotalArticulos = sale.TotalItems
        };
    }

    public static DetalleVentaEntity ToEntity(this SaleDetail detail, int saleId)
    {
        if (detail is null) return null!;

        return new DetalleVentaEntity(0, saleId, detail.Product.ProductID)
        {
            PrecioUnitario = detail.UnitPrice,
            Cantidad = detail.Quantity,
            TotalDetalle = detail.TotalDetail,
            FechaInicioRegistro = detail.FechaInicioRegistro,
            FechaFinalRegistro = detail.FechaFinalRegistro
        };
    }
}
