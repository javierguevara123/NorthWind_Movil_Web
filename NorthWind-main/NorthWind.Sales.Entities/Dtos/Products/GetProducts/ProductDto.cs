namespace NorthWind.Sales.Entities.Dtos.Products.GetProducts;

/// <summary>
/// DTO de solo lectura para representar un producto en listados.
/// Contiene información resumida del producto.
/// </summary>
public class ProductDto(
    int id,
    string name,
    short unitsInStock,
    decimal unitPrice,
    string imageUrl) // <--- CAMBIO 1: Cambiar a minúscula "imageUrl"
{
    public int Id => id;
    public string Name => name;
    public short UnitsInStock => unitsInStock;
    public decimal UnitPrice => unitPrice;

    // CAMBIO 2: La propiedad pública (Mayúscula) retorna el parámetro (minúscula)
    public string ImageUrl => imageUrl;

    // Propiedades calculadas (opcional)
    public decimal TotalValue => unitsInStock * unitPrice;
    public bool IsLowStock => unitsInStock < 10;
}