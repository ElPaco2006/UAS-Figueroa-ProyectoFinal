namespace ProyectoFinal.Models.Product;

public class UpdateRequest
{
    public string Name { get; set; } = "__keep__";
    public decimal Price { get; set; } = decimal.MinusOne;
}