using System.Net;
using System.Net.Sockets;

namespace ProyectoFinal.Services;

public class FileService
{
    const string BaseDirectory = "/tmp/UAS/ProyectoFinal";
    public FileService()
    {
        Directory.CreateDirectory(BaseDirectory);
        Directory.SetCurrentDirectory(BaseDirectory);
    }

    public Socket GetSocket()
    {
        var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 0));
        socket.Listen(1);
        
        return socket;
    }

    public string GetUserFilesDirectory(Guid userID)
    {
        var d = Path.Combine(BaseDirectory, "Files", userID.ToString());
        if (!Directory.Exists(d)) Directory.CreateDirectory(d);
        return d;
    }

    public string? ReceiveFile(Socket socket)
    {
        try
        {
            using (socket)
            {
                using (var client = socket.Accept())
                {
                    client.ReceiveTimeout = 15000;

                    using (var stream = new NetworkStream(client))
                    using (var file = GetTempFile())
                    {
                        var buffer = new byte[4096];
                        int bytesRead;

                        while ((bytesRead = stream.Read(
                                   buffer, 0, buffer.Length)) > 0)
                        {
                            file.Write(buffer, 0, bytesRead);
                        }

                        file.Flush();
                        return file.Name;
                    }
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            return null;
        }
    }
    
    public FileStream GetTempFile()
    {
        return File.Open(Path.GetTempFileName(), FileMode.Create, FileAccess.Write, FileShare.None);
    }
}