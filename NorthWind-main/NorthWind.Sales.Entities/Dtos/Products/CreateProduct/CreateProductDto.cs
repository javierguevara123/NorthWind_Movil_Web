namespace NorthWind.Sales.Entities.Dtos.Products.CreateProduct
{
    public class CreateProductDto(
        string name,
        short unitsInStock,
        decimal unitPrice,
        string imageUrl = "https://via.placeholder.com/150") // 1. Cambiado a minúscula (parámetro)
    {
        public string Name => name;
        public short UnitsInStock => unitsInStock;
        public decimal UnitPrice => unitPrice;

        // 2. La propiedad pública (Mayúscula) retorna el parámetro (minúscula)
        public string ImageUrl => imageUrl;
    }
}