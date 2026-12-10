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
            ProductId = row.Field<Guid>("product_id"),
            UserId = row.Field<Guid>("user_id"),
            Name = row.Field<string>("name")!,
            Price = row.Field<decimal>("price")
        };
    }
}