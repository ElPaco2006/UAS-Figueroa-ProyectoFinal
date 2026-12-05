using System.Data;
using System.Data.Odbc;

namespace ProyectoFinal.Services;

public class DatabaseService(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString("Database") ??
                                                throw new InvalidOperationException("Missing connection string");

    public const string NotFound = "02000";
    public const string InsufficientPermissions = "42501";
    public const string UniqueViolation = "23505";
    
    public async Task<int> ExecuteAsync(string sql, params OdbcParameter[] parameters)
    {
        await using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new OdbcCommand(sql, connection);

        command.Parameters.AddRange(parameters);

        return await command.ExecuteNonQueryAsync();
    }

    public async Task<DataTable> ExecuteQueryAsync(string sql, params OdbcParameter[] parameters)
    {
        await using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new OdbcCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        await using var reader = await command.ExecuteReaderAsync();

        var table = new DataTable();
        table.Load(reader);

        return table;
    }

    public async Task<object?> ExecuteScalarAsync(string sql, params OdbcParameter[] parameters)
    {
        await using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new OdbcCommand(sql, connection);
        command.Parameters.AddRange(parameters);

        return await command.ExecuteScalarAsync();
    }

    public static IResult ExceptionHandler(OdbcException exception)
    {
        foreach (OdbcError error in exception.Errors)
        {
            if (error.SQLState == DatabaseService.InsufficientPermissions) return Results.StatusCode(403);
            if (error.SQLState == DatabaseService.NotFound) return Results.NotFound();
        }

        return Results.InternalServerError();
    }
}