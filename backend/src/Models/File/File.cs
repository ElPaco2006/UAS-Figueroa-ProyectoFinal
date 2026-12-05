
using System.Data;

namespace ProyectoFinal.Models.File;

public class File
{
    public Guid FileId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } =  Guid.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    
    public static explicit operator File(DataRow row)
    {
        return new File
        {
            FileId = (Guid)row["file_id"],
            UserId = (Guid)row["user_id"],
            FileName = (string)row["filename"],
            FilePath = (string)row["filepath"]
        };
    }
}