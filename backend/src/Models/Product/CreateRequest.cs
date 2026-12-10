using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace ProyectoFinal.Models.Product;

public class CreateRequest
{
    [Required] public string? Name { get; set; } = null;
    [Required] public decimal? Price { get; set; } = null;
}