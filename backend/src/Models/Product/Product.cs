using System.Data;

namespace ProyectoFinal.Models.Product;

public class Product
{
    public Guid ProductId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } =  Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;
    
    public static explicit operator Product(DataRow row)
    {
        return new Product
        {
            ProductId = (Guid)row["FileId"],
            UserId = (Guid)row["UserId"],
            Name = (string)row["FileName"],
            Price = (decimal)row["FilePath"]
        };
    }
}