using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoManager.Domain.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; }
        public string? Description { get; }
        public DateTime DueDate { get; }
        public bool IsCompleted { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        public TodoItem(string title, string? description, DateTime dueDate)
        {
            if(string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Titel is verplicht.");
            }

            this.Title = title;
            this.Description = description;
            this.DueDate = dueDate;
            this.IsCompleted = false;
            this.CompletedAt = null;

        }

        public void MarkAsCompleted()
        {
            if (IsCompleted)
            {
                return;
            }

            this.IsCompleted = true;
            this.CompletedAt = DateTime.Now;
        }

        public override string ToString()
        {
            string status = IsCompleted ? "[Done]" : "[Open]";
            return $"{status} {Title} (due {DueDate:dd/MM/yyyy})";
        }

    }
}
