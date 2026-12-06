
using ProyectoFinal.Services;

const string dir = "/tmp/UAS/ProyectoFinal";
Directory.CreateDirectory(dir);
Directory.SetCurrentDirectory(dir);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddSingleton<DatabaseService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();
