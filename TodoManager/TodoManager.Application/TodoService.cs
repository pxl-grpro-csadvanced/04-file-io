using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoManager.Domain.Models;
using TodoManager.Infrastructure;

namespace TodoManager.Application
{
    public class TodoService
    {
        private TodoJsonRepository _repository;
        private FileLogger _logger;

        public TodoService()
        {
            _repository = new TodoJsonRepository();
            _logger = new FileLogger();
        }

        public List<TodoItem> GetTodos()
        {
            return _repository.GetAll();
        }

        public void AddTodo(string title, string? description, DateTime dueDate)
        {
            TodoItem? duplicate = _repository.GetAll().Find(todo => todo.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase));

            if(duplicate is not null)
            {
                InvalidOperationException ex = new InvalidOperationException("Deze todo bestaat al.");
                _logger.LogError(ex);
                throw ex;
            }

            TodoItem newTodo = new TodoItem(title, description, dueDate);
            _repository.Add(newTodo);
            _logger.Log("ADD", $"TodoItem: {newTodo.Title}");
        }

        public void CompleteTodo(TodoItem todo)
        {
            TodoItem existing = _repository.Get(todo.Id);
            existing.MarkAsCompleted();
            _logger.Log("COMPLETE", $"TodoItem: {todo.Title}");
        }

        public void DeleteTodo(TodoItem todo)
        {
            if (todo.DueDate.Date < DateTime.Today)
            {
                InvalidOperationException ex = new InvalidOperationException("De deadline van deze taak is verstreken.");
                _logger.LogError(ex);
                throw ex;
            }

            if (todo.IsCompleted)
            {
                InvalidOperationException ex = new InvalidOperationException("Deze taak is reeds voltooid.");
                _logger.LogError(ex);
                throw ex;
            }

            _repository.Remove(todo);
            _logger.Log("REMOVE", $"TodoItem: {todo.Title}");
        }
    }
}
