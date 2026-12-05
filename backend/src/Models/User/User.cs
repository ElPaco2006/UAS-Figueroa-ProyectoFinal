using System.Data;

namespace ProyectoFinal.Models.User;

public class User
{
    public Guid UserId { get; set; } =  Guid.Empty;
    public string Username { get; set; } = string.Empty;
    public string? FirstName { get; set; } = null;
    public string? LastName { get; set; } = null;
    public string? Email { get; set; } = null;
    
    public static explicit operator User(DataRow row)
    {
        return new User
        {
            UserId = (Guid)row["user_id"],
            Username = (string)row["username"],
            FirstName = (string?)row["first_name"],
            LastName = (string?)row["last_name"],
            Email = (string?)row["email"]
        };
    }
}