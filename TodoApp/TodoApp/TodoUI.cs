namespace TodoApp
{
    public class TodoUI
    {
        private readonly TodoService service = new();

        public void Run()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== TODO APP =====");
                Console.WriteLine("1. Xem danh sách");
                Console.WriteLine("2. Thêm công việc");
                Console.WriteLine("3. Hoàn thành");
                Console.WriteLine("4. Xóa");
                Console.WriteLine("0. Thoát");

                Console.Write("Chọn: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowTodos();
                        break;

                    case "2":
                        AddTodo();
                        break;

                    case "3":
                        CompleteTodo();
                        break;

                    case "4":
                        DeleteTodo();
                        break;

                    case "0":
                        return;
                }
            }
        }

        private void ShowTodos()
        {
            Console.Clear();

            var todos = service.GetTodos();

            foreach (var todo in todos)
            {
                Console.WriteLine(todo);
            }

            Console.ReadKey();
        }

        private void AddTodo()
        {
            Console.Clear();

            Console.Write("Nhập công việc: ");

            string title = Console.ReadLine();

            service.AddTodo(title);
        }

        private void CompleteTodo()
        {
            Console.Clear();

            Console.Write("Nhập ID hoàn thành: ");

            int id = int.Parse(Console.ReadLine());

            service.CompleteTodo(id);
        }

        private void DeleteTodo()
        {
            Console.Clear();

            Console.Write("Nhập ID xóa: ");

            int id = int.Parse(Console.ReadLine());

            service.DeleteTodo(id);
        }
    }
}