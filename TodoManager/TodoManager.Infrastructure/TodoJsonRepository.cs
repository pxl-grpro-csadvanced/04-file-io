using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TodoManager.Domain;
using TodoManager.Domain.Models;

namespace TodoManager.Infrastructure
{
    public class TodoJsonRepository
    {
        private readonly string _filePath = "todos.json";

        public TodoJsonRepository()
        {
            if (!File.Exists(_filePath))
            {
                // Maak een leeg JSON-bestand aan met een lege lijst
                File.WriteAllText(_filePath, "[]");
            }
        }

        public List<TodoItem> GetAll()
        {
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<TodoItem>();
            }

            List<TodoItem>? items =
                JsonSerializer.Deserialize<List<TodoItem>>(json);

            return items ?? new List<TodoItem>();
        }

        public TodoItem? Get(int id)
        {
            List<TodoItem> items = GetAll();
            return items.Find(t => t.Id == id);
        }

        public void Add(TodoItem item)
        {
            List<TodoItem> items = GetAll();

            // Bepaal volgende unieke Id
            int nextId = items.Count == 0
                ? 1
                : items.Max(t => t.Id) + 1;

            item.Id = nextId;

            items.Add(item);

            SaveAll(items);
        }

        public void Update(TodoItem changedTodoItem)
        {
            List<TodoItem> items = GetAll();
            TodoItem existing = items.Find(t => t.Id == changedTodoItem.Id);

            if (existing is null)
            {
                throw new InvalidOperationException("De taak die u probeert te wijzigen bestaat niet.");
            }

            items[items.IndexOf(existing)] = changedTodoItem;
            SaveAll(items);
        }

        public bool Remove(TodoItem item)
        {
            List<TodoItem> items = GetAll();

            bool removed = items.Remove(item);

            if (removed)
            {
                SaveAll(items);
            }

            return removed;
        }

        private void SaveAll(List<TodoItem> items)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(items, options);

            File.WriteAllText(_filePath, json);
        }
    }
}