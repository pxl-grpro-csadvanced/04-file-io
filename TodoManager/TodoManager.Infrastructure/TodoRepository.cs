using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoManager.Domain.Models;

namespace TodoManager.Infrastructure
{
    public class TodoRepository
    {
        private List<TodoItem> _todoItems;

        public TodoRepository()
        {
            _todoItems = new List<TodoItem>();
        }

        public List<TodoItem> GetAll() 
        {
            return _todoItems.ToList();
        }

        public TodoItem Get(int id)
        {
            return _todoItems.Find(todo => todo.Id == id);
        }

        public void Add(TodoItem item)
        {
            // TODO: bepaal het volgende uniek Id
            // TIP: Count + 1
            // TODO: voeg toe aan _todos
            item.Id = _todoItems.Count + 1;

            _todoItems.Add(item);
        }

        public bool Remove(TodoItem item)
        {
            // TODO: verwijder het item en return true/false
            return _todoItems.Remove(item);
        }
    }
}
