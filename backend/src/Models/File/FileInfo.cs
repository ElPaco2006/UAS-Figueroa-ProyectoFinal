using System.Data;

namespace ProyectoFinal.Models.File;

public class FileInfo
{
    public string Owner { get; set; } = string.Empty;
    public string Filename { get; set; } = string.Empty;

    public static explicit operator FileInfo(DataRow row)
    {
        return new FileInfo
        {
            Owner = row.Field<string>("username")!,
            Filename = row.Field<string>("filename")!
        };
    }
}