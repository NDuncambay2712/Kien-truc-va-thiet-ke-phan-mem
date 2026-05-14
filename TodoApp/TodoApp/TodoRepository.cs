namespace TodoApp
{
    public class TodoRepository
    {
        private readonly List<Todo> todos = new();

        public List<Todo> GetAll()
        {
            return todos;
        }

        public Todo GetById(int id)
        {
            return todos.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Todo todo)
        {
            todos.Add(todo);
        }

        public void Delete(int id)
        {
            var todo = GetById(id);

            if (todo != null)
            {
                todos.Remove(todo);
            }
        }

        public void Update(Todo todo)
        {
            var existing = GetById(todo.Id);

            if (existing != null)
            {
                existing.Title = todo.Title;
                existing.IsSuccess = todo.IsSuccess;
            }
        }
    }
}