using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.File;
using ProyectoFinal.Services;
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
            
            
            
            
            string filepath = Path.GetRandomFileName() + Path.GetExtension(request.Filename!);
            var result = await db.ExecuteAsync(
                "INSERT INTO Files (filename, filepath, user_id) VALUES (?, ?, ?);",
                new OdbcParameter("@filename", request.Filename),
                new OdbcParameter("@filepath", filepath),
                new OdbcParameter("@user_id", user_id)
            );

            return Results.Accepted($"/user/{username}/{request.Filename}", new FileInfo
            {
                Owner = username,
                Filename = request.Filename!,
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
}