using System.Data;

namespace ProyectoFinal.Models.Product;

public class ProductsInfo
{
    public string Owner { get; set; } = string.Empty;
    public string[] Products { get; set; } = [];
}