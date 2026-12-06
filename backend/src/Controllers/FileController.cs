using System.Data.Odbc;
using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.File;
using ProyectoFinal.Services;
using File = ProyectoFinal.Models.File.File;
using FileInfo = ProyectoFinal.Models.File.FileInfo;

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

                var out_dir = $"./Files/{user_id}";
                var final_filepath = $"{out_dir}/{request.Filename}";
                var result = db.ExecuteAsync(
                    "INSERT INTO Files (filename, filepath, user_id) VALUES (?, ?, ?);",
                    new OdbcParameter("@filename", request.Filename),
                    new OdbcParameter("@filepath", final_filepath),
                    new OdbcParameter("@user_id", user_id)
                ).Result;
                    
                if (result == 0)
                    System.IO.File.Delete(temp_filepath);
                else
                {
                    if (!Directory.Exists(out_dir)) Directory.CreateDirectory(out_dir);
                    System.IO.File.Move(temp_filepath, final_filepath, true);
                } 
            });
            downloader.Start();

            var uri = $"/api/{username}/files/{request.Filename}";
            var endpoint = socket.LocalEndPoint as IPEndPoint;
            return Results.Accepted(uri, new CreateResponse
            {
                Filepath = uri,
                Host = endpoint!.Address.ToString(),
                Port = endpoint.Port,
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }

    [HttpGet("/api/user/{username}/files/{filename}")]
    public async Task<IResult> Read(string username, string filename)
    {
        return Results.StatusCode(501);
        /*
        try
        {
            var result = await db.ExecuteQueryAsync(
                "SELECT * FROM Products p JOIN Users u ON p.user_id = u.user_id WHERE u.username = ? AND p.name = ?;",
                new OdbcParameter("@username", username),
                new OdbcParameter("@product_name", product_name)
            );

            if (result.Rows.Count == 0) return Results.NotFound();

            var product = (ProductInfo)result.Rows[0];
            return Results.Ok(product);
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
        */
    }

    [HttpPatch("/api/user/{username}/files/{filename}")]
    public async Task<IResult> Update(string username, string filename, [FromBody] UpdateRequest request)
    {
        return Results.StatusCode(501);
        /*
        if (request.Name == "__keep__" && request.Price == decimal.MinusOne)
            return Results.BadRequest();

        try
        {
            var p = await db.ExecuteQueryAsync(
                "SELECT p.* FROM Products p JOIN Users u ON p.user_id = u.user_id WHERE u.username = ? AND p.name = ?;",
                new OdbcParameter("@username", username),
                new OdbcParameter("@product_name", product_name)
            );

            if (p.Rows.Count == 0) return Results.NotFound();

            var new_product = (Product)p.Rows[0];
            if (request.Name != "__keep__") new_product.Name = request.Name;
            if (request.Price != decimal.MinusOne) new_product.Price = request.Price;

            var result = await db.ExecuteAsync(
                "UPDATE Products SET name = ?, price = ? WHERE product_id = ?;",
                new OdbcParameter("@new_name", new_product.Name),
                new OdbcParameter("@new_price", new_product.Price),
                new OdbcParameter("@product_id", new_product.ProductId)
            );

            if (result == 0) return Results.InternalServerError();

            return Results.Ok(new ProductInfo
            {
                Owner = username,
                Name = new_product.Name,
                Price = new_product.Price,
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
        */
    }

    [HttpDelete("/api/user/{username}/files/{filename}")]
    public async Task<IResult> Delete(string username, string product_name)
    {
        return Results.StatusCode(501);
        /*
        try
        {
            var result = await db.ExecuteAsync(
                "DELETE FROM Products p USING Users u WHERE u.username = ? AND p.name = ?;",
                new OdbcParameter("@username", username),
                new OdbcParameter("@product_name", product_name)
            );

            if (result == 0) return Results.NotFound();

            return Results.NoContent();
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
        */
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