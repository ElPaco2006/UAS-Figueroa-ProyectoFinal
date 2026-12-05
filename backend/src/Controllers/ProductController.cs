using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.Product;
using ProyectoFinal.Models.User;
using ProyectoFinal.Services;
using CreateRequest = ProyectoFinal.Models.Product.CreateRequest;
using UpdateRequest = ProyectoFinal.Models.Product.UpdateRequest;

namespace ProyectoFinal.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController(DatabaseService db) : ControllerBase
{
    [HttpPost("/api/{username}/products")]
    public async Task<IResult> Create(string username, [FromBody] CreateRequest request)
    {
        try
        {
            var user_id = (Guid?)await db.ExecuteScalarAsync(
                "SELECT user_id FROM users WHERE username = ?;",
                new OdbcParameter("@username", username)
            );

            if (user_id == null) return Results.NotFound();

            var result = await db.ExecuteAsync(
                "INSERT INTO Products (name, price, user_id) VALUES (?, ?, ?);",
                new OdbcParameter("@name", request.Name),
                new OdbcParameter("@price", request.Price),
                new OdbcParameter("@user_id", user_id)
            );

            return Results.Created($"/user/{username}/{request.Name}", new ProductInfo
            {
                Owner = username,
                Name = request.Name,
                Price = request.Price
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

    [HttpPatch("/api/user/{username}")]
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

    [HttpDelete("/api/user/{username}")]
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