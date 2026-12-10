using System.Data;
using System.Data.Odbc;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.File;
using ProyectoFinal.Services;
using File = ProyectoFinal.Models.File.File;
using FileInfo = ProyectoFinal.Models.File.FileInfo;
using FileIO = System.IO.File;

namespace ProyectoFinal.Controllers;

[ApiController]
[Route("[controller]")]
public class FileController(DatabaseService db, FileService fs) : ControllerBase
{
    [HttpGet("/api/{username}/files")]
    public async Task<IResult> Read(string username)
    {
        try
        {
            var result = await db.ExecuteQueryAsync(
                "SELECT f.* FROM Files f JOIN Users u ON f.user_id = u.user_id WHERE u.username = ?;",
                new OdbcParameter("@username", username)
            );
            if (result.Rows.Count == 0) return Results.NoContent();

            List<string> files = [];
            foreach (DataRow row in result.Rows)
            {
                files.Add(((File)row).Filename);
            }

            return Results.Ok(new FilesInfo
            {
                Owner = username,
                Files = files.ToArray()
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }
    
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

            var socket = fs.GetSocket();
            var receiver = new Thread(() =>
            {
                var tempPath = fs.ReceiveFile(socket);
                if (tempPath == null) return;

                var finalPath = Path.Combine(fs.GetUserFilesDirectory((Guid)user_id), request.Filename!);
                var result = db.ExecuteAsync(
                    "INSERT INTO Files (filename, filepath, user_id) VALUES (?, ?, ?);",
                    new OdbcParameter("@filename", request.Filename),
                    new OdbcParameter("@filepath", finalPath),
                    new OdbcParameter("@user_id", user_id)
                ).Result;

                if (result > 0) FileIO.Move(tempPath, finalPath, true);
                else FileIO.Delete(tempPath);
            });
            receiver.Start();

            var uri = $"/api/{username}/files/{request.Filename}";
            var endpoint = socket.LocalEndPoint as IPEndPoint;
            return Results.Accepted(uri, new FileOperation
            {
                EndPoint = new EndPoint
                {
                    Host = endpoint!.Address.ToString(),
                    Port = endpoint.Port
                },
                File = new FileInfo
                {
                    Owner = username,
                    Filename = request.Filename!
                }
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
            
            var file = (File)result.Rows[0];
            var socket =  fs.GetSocket();
            new Thread(() => fs.SendFile(socket, file.Filepath)).Start();
            var endpoint = (socket.LocalEndPoint as IPEndPoint)!;
            return Results.Ok(new FileOperation
            {
                File = new FileInfo
                {
                    Owner = username,
                    Filename = filename
                },
                EndPoint = new EndPoint
                {
                    Host = endpoint.Address.ToString(),
                    Port = endpoint.Port
                }
            });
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

            var newFile = (File)p.Rows[0];
            if (request.Filename != "__keep__") newFile.Filename = request.Filename;

            var result = await db.ExecuteAsync(
                "UPDATE Files SET filename = ? WHERE file_id = ?;",
                new OdbcParameter("@filename", newFile.Filename)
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
            FileIO.Delete(file.Filepath);

            return Results.NoContent();
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }
}