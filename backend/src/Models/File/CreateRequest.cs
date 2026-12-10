using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.File;

public class CreateRequest
{
    [Required] public string? Filename { get; set; } = null;
}