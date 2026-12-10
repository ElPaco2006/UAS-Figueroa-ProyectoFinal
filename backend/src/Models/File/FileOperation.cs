
using ProyectoFinal.Controllers;

namespace ProyectoFinal.Models.File;

public class FileOperation
{
    public FileInfo File { get; set; } = new FileInfo();
    public required EndPoint EndPoint { get; set; }
}