
using ProyectoFinal.Controllers;

namespace ProyectoFinal.Models.File;

public class FileOperation
{
    public string Uri { get; set; } = string.Empty;
    public FileInfo File { get; set; } = new FileInfo();
    public required EndPoint EndPoint { get; set; }
}