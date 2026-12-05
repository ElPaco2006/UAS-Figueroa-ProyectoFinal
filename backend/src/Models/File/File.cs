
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
            FileId = (Guid)row["FileId"],
            UserId = (Guid)row["UserId"],
            FileName = (string)row["FileName"],
            FilePath = (string)row["FilePath"]
        };
    }
}