using System.Data;

namespace ProyectoFinal.Models.User;

public class UserInfo
{
    public string Username { get; set; } = string.Empty;
    public string? FirstName { get; set; } = null;
    public string? LastName { get; set; } = null;
    public string? Email { get; set; } = null;

    public static explicit operator UserInfo(DataRow row)
    {
        return new UserInfo
        {
            Username = row.Field<string>("username")!,
            FirstName = row.Field<string?>("first_name"),
            LastName = row.Field<string?>("last_name"),
            Email = row.Field<string?>("email")
        };
    }
    
    public static implicit operator UserInfo(User user)
    {
        return new UserInfo
        {
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email
        };
    }
}