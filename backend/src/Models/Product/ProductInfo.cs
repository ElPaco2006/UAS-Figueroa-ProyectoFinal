using System.Data;

namespace ProyectoFinal.Models.Product;

public class ProductInfo
{
    public string Owner { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;

    public static explicit operator ProductInfo(DataRow row)
    {
        return new ProductInfo
        {
            Owner = row.Field<string>("username")!,
            Name = row.Field<string>("name")!,
            Price = row.Field<decimal>("price"),
        };
    }
}