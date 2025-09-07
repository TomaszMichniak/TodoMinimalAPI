using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using ToDoMinimalAPI.DTO;
using ToDoMinimalAPI.Models;
using ToDoMinimalAPI.Services;

namespace ToDoMinimalAPI.Endpoints
{
    public static class TodoEndpoints
    {
        public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder routes) {
            var group = routes.MapGroup("/todos");

            group.MapGet("/", async (TodoService service) =>
                Results.Ok(await service.GetAllTodosAsync()));

            group.MapGet("/{id:Guid}", async (Guid id, TodoService service) =>
                await service.GetByIdAsync(id) is { } todo
                    ? Results.Ok(todo)
                    : Results.NotFound());

            group.MapGet("/incoming", async (TodoService service,TodoPeriod period) =>
                await service.GetIncomingAsync(period) is { } todo
                    ? Results.Ok(todo)
                    : Results.BadRequest());

            group.MapPost("/", async (TodoCreateDto todo, TodoService service) =>
            {
                var validationResults = new List<ValidationResult>();
                var context = new ValidationContext(todo, null, null);
                if (!Validator.TryValidateObject(todo, context, validationResults, true))
                {
                    return Results.BadRequest(validationResults);
                }

                var created = await service.CreateAsync(todo);
                return Results.Created($"/todos/{created.Id}", created);
            });

            group.MapPut("/", async (TodoUpdateDto updatedTodo, TodoService service) =>
                await service.UpdateAsync(updatedTodo) is { } todo
                    ? Results.Ok(todo)
                    : Results.NotFound());

            group.MapPatch("/{id:Guid}/percent", async (Guid id, int percent, TodoService service) =>
                await service.SetPercentCompleteAsync(id, percent) is { } todo
                    ? Results.Ok(todo)
                    : Results.NotFound());

            group.MapDelete("/{id:Guid}", async (Guid id, TodoService service) =>
                await service.DeleteAsync(id)
                    ? Results.NoContent()
                    : Results.NotFound());

            group.MapPatch("/{id:Guid}/markAsDone", async (Guid id, TodoService service) => 
                await service.MarkAsDone(id) is { } todo
                    ? Results.Ok(todo)
                    : Results.NotFound());
            return routes;
        }
    }
}
