using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp
{
    public class TodoRepository
    {
        private readonly List<Todo> _todos = new();
        private int _nextId = 1;
        private readonly string _filepath = "todos.txt";
        private void LoadFromFile()
        {
            if (!File.Exists(_filepath)) return;
            foreach (var Line in File.ReadAllLines(_filepath))
            {
                var item = Todo.FromFileString(Line);
                _todos.Add(item);
                if (item.Id >= _nextId)
                    _nextId = item.Id + 1;
            }
        }
        public TodoRepository()
        {
            LoadFromFile();
        }
        public List<Todo> GetAll() => _todos;
        public Todo AddTodo(string title)
        {
            var item = new Todo()
            {
                Id = _nextId,
                Title = title,
                IsSuccess = false
            };
            _todos.Add(item);
            SaveChange();
            return item;
        }

        private void SaveChange()
        {
            File.WriteAllLines(
                _filepath,
                _todos.Select(x => x.ToFileString())
            );
        }
        public bool UpdateTodo(int id, string newTitle)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                item.Title = newTitle;
                SaveChange();
                return true;
            }
            return false;
        }
        public bool DeleteTodo(int id)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                _todos.Remove(item);
                SaveChange();
                return true;
            }
            return false;
        }
        public bool ToggleTodo(int id)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                item.IsSuccess = !item.IsSuccess;
                SaveChange();
                return true;
            }
            return false;
        }
    }
}
