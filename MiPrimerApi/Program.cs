using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.Datos;
using MiPrimerAPI.Endpoints;
using MiPrimerAPI.Entidades;
using MiPrimerAPI.Modelos.Request;
using System.Net;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.AddTareasEndpoints();
app.AddTareasEndpointsV2();

app.MapGet("/",()=> 
{
    return "Hola Mundo";

});

app.MapGet("/v2/saludo", (HttpRequest request, HttpResponse response) =>
{
    var nombre = request.Query["nombre"];
    var apellido = request.Query["apellido"];
    response.WriteAsync($"hola {nombre} {apellido}");
});

app.MapGet("/saludo", (string nombre, string apellido) =>
{
    return $"hola {nombre} {apellido}";
});

app.MapGet("/consultaSaldo", (HttpRequest request, HttpResponse response) =>
{
    var clave = request.Headers["X-Clave"];

    if (string.IsNullOrEmpty(clave))
    {
        response.StatusCode = (int)StatusCodes.Status403Forbidden;
        return response.WriteAsync("Header con la clave no enviada");
    }
    if (clave != "MiPassword")
    {
        response.StatusCode = (int)StatusCodes.Status401Unauthorized;
        return response.WriteAsync("Clave invalida");
    }
    response.StatusCode = (int)StatusCodes.Status200OK;
    return response.WriteAsync("Tu saldo es $399");

});

app.MapGet("/v2/consultaSaldo", ([FromHeader(Name ="X-Clave")]string clave) =>
{
    if(string.IsNullOrEmpty(clave))
        return Results.Forbid();

    if (clave != "MiPassword")
        return Results.Unauthorized();

    return Results.Ok("Tu saldo es $399");
});


#region No usar

/*var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();*/
#endregion

app.Run();

