namespace ProyectoFinal.Models.Product;

public class CreateRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;
}