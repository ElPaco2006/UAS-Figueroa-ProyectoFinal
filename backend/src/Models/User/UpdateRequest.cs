using System.Data;

namespace ProyectoFinal.Models.User;

public class UpdateRequest
{
    public string Username { get; set; } = "__keep__";
    public string Password { get; set; } = "__keep__";
    public string? FirstName { get; set; } = "__keep__";
    public string? LastName { get; set; } = "__keep__";
    public string? Email { get; set; } = "__keep__";
}