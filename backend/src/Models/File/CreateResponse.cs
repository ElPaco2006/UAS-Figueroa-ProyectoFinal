
namespace ProyectoFinal.Models.File;

public class CreateResponse : FileInfo
{
    public string Host {get; set;} = string.Empty;
    public int Port {get; set;} = 0;
    
    public string Uri {get; set;} = string.Empty;
}