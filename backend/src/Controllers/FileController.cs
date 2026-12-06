using System.Data.Odbc;
using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.File;
using ProyectoFinal.Services;
using File = ProyectoFinal.Models.File.File;
using FileInfo = ProyectoFinal.Models.File.FileInfo;
using FileIO = System.IO.File;

namespace ProyectoFinal.Controllers;

[ApiController]
[Route("[controller]")]
public class FileController(DatabaseService db) : ControllerBase
{
    [HttpPost("/api/{username}/files")]
    public async Task<IResult> Create(string username, [FromBody] CreateRequest request)
    {
        try
        {
            var user_id = (Guid?)await db.ExecuteScalarAsync(
                "SELECT user_id FROM users WHERE username = ?;",
                new OdbcParameter("@username", username)
            );

            if (user_id == null) return Results.NotFound();

            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 0));
            var downloader = new Thread(() =>
            {
                var temp_filepath = DownloadFile(socket);
                if (temp_filepath == null) return;

                var final_filepath = Path.Combine(Directory.GetCurrentDirectory(), "Files", user_id.ToString()!,
                    request.Filename!);
                var result = db.ExecuteAsync(
                    "INSERT INTO Files (filename, filepath, user_id) VALUES (?, ?, ?);",
                    new OdbcParameter("@filename", request.Filename),
                    new OdbcParameter("@filepath", final_filepath),
                    new OdbcParameter("@user_id", user_id)
                ).Result;

                if (result == 0) System.IO.File.Delete(temp_filepath);
                else
                {
                    var out_dir = Path.GetDirectoryName(final_filepath)!;
                    if (!Directory.Exists(out_dir)) Directory.CreateDirectory(out_dir);
                    System.IO.File.Move(temp_filepath, final_filepath, true);
                }
            });
            downloader.Start();

            var uri = $"/api/{username}/files/{request.Filename}";
            var endpoint = socket.LocalEndPoint as IPEndPoint;
            return Results.Accepted(uri, new CreateResponse
            {
                Uri = uri,
                Host = endpoint!.Address.ToString(),
                Port = endpoint.Port,
                Owner = username,
                Filename = request.Filename!
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }

    [HttpGet("/api/{username}/files/{filename}")]
    public async Task<IResult> Read(string username, string filename)
    {
        try
        {
            var result = await db.ExecuteQueryAsync(
                "SELECT f.* FROM Files f JOIN Users u ON f.user_id = u.user_id WHERE u.username = ? AND f.filename = ?;",
                new OdbcParameter("@username", username),
                new OdbcParameter("@filename", filename)
            );

            if (result.Rows.Count == 0) return Results.NotFound();

            var product = (FileInfo)result.Rows[0];
            return Results.Ok(product);
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }

    [HttpPatch("/api/{username}/files/{filename}")]
    public async Task<IResult> Update(string username, string filename, [FromBody] UpdateRequest request)
    {
        if (request.Filename == "__keep__")
            return Results.BadRequest();

        try
        {
            var p = await db.ExecuteQueryAsync(
                "SELECT f.* FROM Files f JOIN Users u ON f.user_id = u.user_id WHERE u.username = ? AND f.filename = ?;",
                new OdbcParameter("@username", username),
                new OdbcParameter("@filename", filename)
            );

            if (p.Rows.Count == 0) return Results.NotFound();

            var new_file = (File)p.Rows[0];
            if (request.Filename != "__keep__") new_file.Filename = request.Filename;

            var result = await db.ExecuteAsync(
                "UPDATE Files SET filename = ? WHERE file_id = ?;",
                new OdbcParameter("@filename", new_file.Filename),
                new OdbcParameter("@product_id", new_file.FileId)
            );

            if (result == 0) return Results.InternalServerError();

            return Results.Ok(new FileInfo
            {
                Owner = username,
                Filename = filename
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }

    [HttpDelete("/api/{username}/files/{filename}")]
    public async Task<IResult> Delete(string username, string filename)
    {
        try
        {
            var result = await db.ExecuteQueryAsync(
                "DELETE FROM Files f USING Users u WHERE u.username = ? AND f.filename = ? RETURNING *;",
                new OdbcParameter("@username", username),
                new OdbcParameter("@filename", filename)
            );

            if (result.Rows.Count == 0) return Results.NotFound();

            var file = (File)result.Rows[0];
            System.IO.File.Delete(file.Filepath);

            return Results.NoContent();
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }

    private static string? DownloadFile(Socket socket)
    {
        try
        {
            using (socket)
            {
                socket.ReceiveTimeout = 15000;

                var endpoint = socket.LocalEndPoint as IPEndPoint ?? throw new InvalidOperationException();
                socket.Listen(1);
                Console.WriteLine("Waiting for a connection at " + endpoint.Address + ":" + endpoint.Port + "...");

                using (var client = socket.Accept())
                {
                    Console.WriteLine("Connected");
                    client.ReceiveTimeout = 15000;
                    using (var stream = new NetworkStream(client))
                    {
                        using (var file = System.IO.File.Open(Path.GetTempFileName(), FileMode.Create,
                                   FileAccess.Write, FileShare.None))
                        {
                            Console.WriteLine("Writing to:  " + file.Name);
                            var buffer = new byte[4096];
                            int bytesRead;
                            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                file.Write(buffer, 0, bytesRead);
                            }

                            Console.WriteLine("Wrote " + file.Length + " bytes");
                            return file.Name;
                        }
                    }
                }
            }
        }
        catch (SocketException exception)
        {
            if (exception.SocketErrorCode == SocketError.TimedOut)
            {
                Console.WriteLine("Connection timed out after 15 seconds.");
            }
            else
            {
                Console.WriteLine(exception);
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }

        return null;
    }
}