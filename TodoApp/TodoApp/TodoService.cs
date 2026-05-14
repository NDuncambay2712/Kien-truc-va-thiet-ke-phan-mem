namespace TodoApp
{
    public class TodoService
    {
        private readonly TodoRepository repository = new();

        public List<Todo> GetTodos()
        {
            return repository.GetAll();
        }

        public void AddTodo(string title)
        {
            var todos = repository.GetAll();

            int id = todos.Count == 0
                ? 1
                : todos.Max(x => x.Id) + 1;

            repository.Add(new Todo
            {
                Id = id,
                Title = title,
                IsSuccess = false
            });
        }

        public void DeleteTodo(int id)
        {
            repository.Delete(id);
        }

        public void CompleteTodo(int id)
        {
            var todo = repository.GetById(id);

            if (todo != null)
            {
                todo.IsSuccess = true;
                repository.Update(todo);
            }
        }
    }
}