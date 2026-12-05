using System.Data;

namespace ProyectoFinal.Models.User;

public class User
{
    public Guid UserId { get; set; } =  Guid.Empty;
    public string Username { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    
    public static explicit operator User(DataRow row)
    {
        return new User
        {
            UserId = (Guid)row["UserId"],
            Username = (string)row["FileName"],
            FirstName = (string)row["FilePath"],
            LastName = (string)row["FilePath"],
            Email = (string)row["FilePath"]
        };
    }
}