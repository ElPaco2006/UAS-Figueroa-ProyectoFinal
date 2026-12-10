using System.Data;

namespace ProyectoFinal.Models.File;

public class FilesInfo
{
    public string Owner { get; set; } = string.Empty;
    public string[] Files { get; set; } = [];
}