using System.Data;
using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.Models.File;
using ProyectoFinal.Models.Product;
using ProyectoFinal.Services;
using CreateRequest = ProyectoFinal.Models.Product.CreateRequest;
using File = System.IO.File;
using UpdateRequest = ProyectoFinal.Models.Product.UpdateRequest;

namespace ProyectoFinal.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController(DatabaseService db) : ControllerBase
{
    [HttpGet("/api/{username}/products")]
    public async Task<IResult> Read(string username)
    {
        try
        {
            var result = await db.ExecuteQueryAsync(
                "SELECT * FROM Products p JOIN Users u ON p.user_id = u.user_id WHERE u.username = ?;",
                new OdbcParameter("@username", username)
            );
            if (result.Rows.Count == 0) return Results.NoContent();

            List<string> products = [];
            foreach (DataRow row in result.Rows)
            {
                products.Add(((Product)row).Name);
            }

            return Results.Ok(new ProductsInfo
            {
                Owner = username,
                Products = products.ToArray()
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }    
    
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
                Name = request.Name!,
                Price = request.Price!.Value,
            });
        }
        catch (OdbcException exception)
        {
            return DatabaseService.ExceptionHandler(exception);
        }
    }

    [HttpGet("/api/{username}/products/{product_name}")]
    public async Task<IResult> Read(string username, string product_name)
    {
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
    }

    [HttpPatch("/api/{username}/products/{product_name}")]
    public async Task<IResult> Update(string username, string product_name, [FromBody] UpdateRequest request)
    {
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
    }

    [HttpDelete("/api/{username}/products/{product_name}")]
    public async Task<IResult> Delete(string username, string product_name)
    {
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
    }
}