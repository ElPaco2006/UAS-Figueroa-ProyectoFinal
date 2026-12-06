using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.User;

public class LoginRequest
{
    [Required] public string? Username { get; set; }
    [Required] public string? Password { get; set; }
}