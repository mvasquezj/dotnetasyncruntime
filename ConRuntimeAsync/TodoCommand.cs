namespace ConRuntimeAsync;

public class TodoCommand
{
    private static readonly List<Todo> Todos = new List<Todo>();
    
    public Task<bool> AddTodo(Todo todo, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var t = 0;
        var d = 100 / t;
        Todos.Add(todo);
        return Task.FromResult(true);
    }
    
    public Task<Todo?> GetTodo(string name)
    {
        var todo = Todos.SingleOrDefault(t => string.Equals(t.Name, name, StringComparison.Ordinal));
        return Task.FromResult(todo);
    }
}