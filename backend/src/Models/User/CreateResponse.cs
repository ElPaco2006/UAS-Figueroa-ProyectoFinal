using System.Data;

namespace ProyectoFinal.Models.User;

public class CreateResponse
{
    public string Username { get; set; } = string.Empty;
    public string? FirstName { get; set; } = null;
    public string? LastName { get; set; } = null;
    public string? Email { get; set; } = null;
}