using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.User;

public class CreateRequest
{
    [Required] public string? Username { get; set; }
    [Required] public string? Password { get; set; }
    public string? FirstName { get; set; } = null;
    public string? LastName { get; set; } = null;
    public string? Email { get; set; } = null;
}