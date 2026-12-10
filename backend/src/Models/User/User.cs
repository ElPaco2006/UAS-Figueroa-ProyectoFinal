using System.Data;

namespace ProyectoFinal.Models.User;

public class User
{
    public Guid UserId { get; set; } =  Guid.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? FirstName { get; set; } = null;
    public string? LastName { get; set; } = null;
    public string? Email { get; set; } = null;
    
    public static explicit operator User(DataRow row)
    {
        return new User
        {
            UserId = row.Field<Guid>("user_id"), 
            Username = row.Field<string>("username")!, 
            Password = row.Field<string>("password")!, 
            FirstName = row.Field<string?>("first_name"), 
            LastName = row.Field<string?>("last_name"), 
            Email = row.Field<string?>("email")
        };
    }
}