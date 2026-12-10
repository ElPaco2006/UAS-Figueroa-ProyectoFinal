
using System.Data;

namespace ProyectoFinal.Models.File;

public class File
{
    public Guid FileId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } =  Guid.Empty;
    public string Filename { get; set; } = string.Empty;
    public string Filepath { get; set; } = string.Empty;
    
    public static explicit operator File(DataRow row)
    {
        return new File
        {
            FileId = row.Field<Guid>("file_id"),
            UserId = row.Field<Guid>("user_id"),
            Filename = row.Field<string>("filename")!,
            Filepath = row.Field<string>("filepath")!
        };
    }
}