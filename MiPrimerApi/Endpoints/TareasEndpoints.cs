using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.Datos;
using MiPrimerAPI.Entidades;
using MiPrimerAPI.Modelos.Request;
using System.Net;
using System.Text.Json;

namespace MiPrimerAPI.Endpoints
{
    public static class TareasEndpoints
    {
        public static void AddTareasEndpoints(this WebApplication app)
        {
            app.MapGet("/tareas", () =>
            {
                var repo = new TareaRepo();
                var tareas = repo.ObtenerTodas();
                return tareas;
            });

            app.MapGet("/tareas/{id}", (HttpRequest request, HttpResponse response) =>
            {
                var paramId = request.RouteValues["id"].ToString();
                if (int.TryParse(paramId, out int id))
                {
                    var repo = new TareaRepo();
                    var tarea = repo.ConsultarPorId(id);

                    if (tarea is null)
                    {
                        response.StatusCode = (int)HttpStatusCode.OK;
                        return response.WriteAsync($"Tarea con id {id} no existe");
                    }
                    response.StatusCode = (int)HttpStatusCode.OK;
                    return response.WriteAsJsonAsync(tarea);
                }
                else
                {
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return response.WriteAsync("Peticion no valida");
                }
            });

            app.MapPost("/tareas", ([FromBody] CrearTareaRequest request) =>
            {
                var repo = new TareaRepo();
                var tarea = new Tarea
                {
                    Nombre = request.Nombres,
                    Descripcion = request.Descripcion,
                    Fecha = DateTime.Now,
                    Estacompleta = false
                };
                var TodasLasTareas = repo.CrearTarea(tarea);
                return TodasLasTareas;
            });

            app.MapPut("/tareas/{id}", (HttpRequest request, HttpResponse response) =>
            {
                var paramId = request.RouteValues["id"];

                if (int.TryParse(paramId.ToString(), out var id))
                {
                    var repo = new TareaRepo();
                    var tareaExistente = repo.ConsultarPorId(id);

                    if (tareaExistente is null)
                    {
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return response.WriteAsync($"Tarea con id {id} no existe");
                    }
                    else
                    {
                        ActualizarTareaRequest tareaActualizar;
                        using (StreamReader streamReader = new(request.Body))
                        {
                            var datos = streamReader.ReadToEndAsync().GetAwaiter().GetResult();

                            var document = JsonDocument.Parse(datos);
                            tareaActualizar = JsonSerializer.Deserialize<ActualizarTareaRequest>(document);

                            var tareas = repo.ActualizarTarea(id, tareaActualizar);
                            response.StatusCode = (int)StatusCodes.Status202Accepted;
                            return response.WriteAsync($"Tarea {id} fue actualizado");

                        }

                    }

                }
                else
                {
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return response.WriteAsync("Id no valido o faltante");
                }
            });

            app.MapDelete("/tareas/{id}", (int id) =>
            {
                var repo = new TareaRepo();
                var tareaExistente = repo.ConsultarPorId(id);

                if (tareaExistente is null)
                    return Results.NotFound();
                var tareas = repo.EliminarTarea(id);
                return Results.Ok(tareas);
            });

        }

        public static void AddTareasEndpointsV2(this WebApplication app)
        {
            app.MapGet("/v2/tareas/{id}", (int id) =>
            {
                var repo = new TareaRepo();
                var tarea = repo.ConsultarPorId(id);
                return tarea is null
                ? Results.NotFound($"Tarea con id {id} no existe")
                : Results.Ok(tarea);
            });

            app.MapPut("/v2/tareas/{id}", (int id, [FromBody] ActualizarTareaRequest actualizarTarea) =>
            {
                var repo = new TareaRepo();
                var tareaExistente = repo.ConsultarPorId(id);

                if (tareaExistente is null)
                    return Results.NotFound();
                var tareas = repo.ActualizarTarea(id, actualizarTarea);
                return Results.Ok(tareas);
            });

        }
    }
}
