using System.Net;
using System.Net.Sockets;

namespace ProyectoFinal.Services;

public class FileService
{
    const string BaseDirectory = "/tmp/UAS/ProyectoFinal";
    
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
                if (!socket.Poll(40000000, SelectMode.SelectRead))
                {
                    throw new TimeoutException("Connection timeout.");
                }
                
                using (var client = socket.Accept())
                {
                    //client.ReceiveTimeout = 30000;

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
    
    public void SendFile(Socket socket, string filepath)
    {
        try
        {
            using (socket)
            {
                if (!socket.Poll(40000000, SelectMode.SelectRead))
                {
                    throw new TimeoutException("Connection timeout.");
                }
                
                using (var client = socket.Accept())
                {
                    //client.ReceiveTimeout = 30000;

                    using (var stream = new NetworkStream(client))
                    using (var file = File.Open(filepath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        var buffer = new byte[4096];
                        int bytesRead;

                        while ((bytesRead = file.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            stream.Write(buffer, 0, bytesRead);
                        }
                    }
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }    
    
    public FileStream GetTempFile()
    {
        return File.Open(Path.GetTempFileName(), FileMode.Create, FileAccess.Write, FileShare.None);
    }
}