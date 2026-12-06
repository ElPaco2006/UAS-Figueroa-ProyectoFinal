using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.User;
using ProyectoFinal.Services;
using LoginRequest = ProyectoFinal.Models.User.LoginRequest;

namespace ProyectoFinal.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(DatabaseService db) : ControllerBase
{
    [HttpGet("/api/login")]
    public async Task<IResult> Create([FromBody] LoginRequest request)
    {
        try
        {
            var result = await db.ExecuteQueryAsync(
                "SELECT * FROM Users WHERE username = ? AND password = ?;",
                new OdbcParameter("@username", request.Username),
                new OdbcParameter("@password", request.Password)
            );

            if (result.Rows.Count == 0) return Results.Unauthorized();

            return Results.Created("/user/" + request.Username, (UserInfo)result.Rows[0]);
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }
    
    [HttpPost("/api/user")]
    public async Task<IResult> Create([FromBody] CreateRequest request)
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
                Username = request.Username!,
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

    [HttpGet("/api/{username}")]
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

    [HttpPatch("/api/{username}")]
    public async Task<IResult> Update(string username, [FromBody] UpdateRequest request)
    {
        if (request.Username == "__keep__" &&
            request.Password == "__keep__" &&
            request.FirstName == "__keep__" &&
            request.LastName == "__keep__" &&
            request.Email == "__keep__")
            return Results.BadRequest();

        try
        {
            var u = await db.ExecuteQueryAsync(
                "SELECT * FROM users WHERE username = ?;",
                new OdbcParameter("@username", username)
            );

            if (u.Rows.Count == 0) return Results.NotFound();

            var new_user = (User)u.Rows[0];
            if (request.Username != "__keep__") new_user.Username = request.Username;
            if (request.Password != "__keep__") new_user.Password = request.Password;
            if (request.FirstName != "__keep__") new_user.FirstName = request.FirstName;
            if (request.LastName != "__keep__") new_user.LastName = request.LastName;
            if (request.Email != "__keep__") new_user.Email = request.Email;

            var result = await db.ExecuteAsync(
                "UPDATE Users SET username = ?, password = ?, first_name = ?, last_name = ?, email = ? WHERE user_id = ?;",
                new OdbcParameter("@new_username", new_user.Username),
                new OdbcParameter("@new_password", new_user.Password),
                new OdbcParameter("@new_first_name", new_user.FirstName),
                new OdbcParameter("@new_last_name", new_user.LastName),
                new OdbcParameter("@new_email", new_user.Email),
                new OdbcParameter("@user_id", new_user.UserId)
            );

            if (result == 0) return Results.InternalServerError();

            return Results.Ok((UserInfo)new_user);
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }
    
    [HttpDelete("/api/{username}")] 
    public async Task<IResult> Delete(string username)
    {
        try
        {
            var result = await db.ExecuteAsync(
                "DELETE FROM Users WHERE username = ?;",
                new OdbcParameter("@username", username)
            );

            if (result == 0) return Results.NotFound();
            
            return Results.NoContent();
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }
}