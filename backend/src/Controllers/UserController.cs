using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.User;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(DatabaseService db) : ControllerBase
{
    [HttpPost("/api/user")]
    public async Task<IResult> Create([FromBody]CreateRequest request)
    {
        try
        {
            var result = await db.ExecuteAsync(
                "INSERT INTO Users (username, password, first_name, last_name, email) VALUES (?, ?, ?, ?, ?);",
                new OdbcParameter("@username", request.Username),
                new OdbcParameter("@password", request.Password),
                new OdbcParameter("@first_name", request.FirstName),
                new OdbcParameter("@last_name", request.LastName),
                new OdbcParameter("@email", request.Email)
                );
            
            return Results.Created("/user/" + request.Username, new UserInfo
            {
                Username = request.Username,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }

    [HttpGet("/api/user/{username}")]
    public async Task<IResult> Read(string username)
    {
        try
        {
            var result = await db.ExecuteQueryAsync(
                "SELECT * FROM users WHERE username = ?;",
                new OdbcParameter("@username", username)
                );
            
            if (result.Rows.Count == 0) return Results.NotFound();
            
            var user = (UserInfo)result.Rows[0];
            return Results.Ok(user);
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }
    
    
}