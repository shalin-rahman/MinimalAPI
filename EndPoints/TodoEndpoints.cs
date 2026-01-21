using MinimalAPI.Models;
using MinimalAPI.Services;

namespace MinimalAPI.EndPoints
{

    /// <summary>
    /// When you write app.MapTodoEndpoints(), 
    /// the compiler actually rewrites it behind the scenes to a traditional static call: TodoEndpoints.MapTodoEndpoints(app). 
    /// Because the compiler needs to find this method quickly without instantiating an object, the containing class must be static.
    /// </summary>
    public static class TodoEndpoints
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="app"></param>
        public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/todos");

            group.MapGet("/", async (ITodoService service) =>
                Results.Ok(await service.GetAllAsync()));

            group.MapGet("/{id}", async (int id, ITodoService service) =>
                await service.GetByIdAsync(id) is Todo todo
                    ? Results.Ok(todo)
                    : Results.NotFound());

            group.MapPost("/", async (Todo todo, ITodoService service) =>
            {
                await service.AddAsync(todo);
                return Results.Created($"/todos/{todo.Id}", todo);
            });
        }
    }
}
