using MinimalAPI.Models;

namespace MinimalAPI.Services
{
    public class TodoService : ITodoService
    {
        // Mocking an in-memory database
        //private static readonly List<Todo> _todos = new()
        //{
        //    new Todo { Id = 1, Task = "Learn Minimal APIs", IsCompleted = false },
        //    new Todo { Id = 2, Task = "Build a Demo", IsCompleted = true }
        //};

        private static readonly List<Todo> _todos = new();

        public async Task<IEnumerable<Todo>> GetAllAsync() => await Task.FromResult(_todos);

        public async Task AddAsync(Todo todo)
        {
            _todos.Add(todo);
            await Task.CompletedTask;
        }

        public async Task<Todo?> GetByIdAsync(int id) =>
            await Task.FromResult(_todos.FirstOrDefault(t => t.Id == id));
    }
}