using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using TodoManager.Application;
using TodoManager.Domain.Models;

// using TodoManager.Application.Services;
// using TodoManager.Domain.Models;

namespace TodoManager.WPF
{
    public partial class TodoListWindow : Window
    {
        private readonly TodoService _todoService;

        public TodoListWindow()
        {
            InitializeComponent();

            _todoService = new TodoService();

            RefreshTodos();
        }

        private void RefreshTodos()
        {
            todosListBox.Items.Clear();

            List<TodoItem> todos = _todoService.GetTodos();

            foreach (TodoItem todo in todos)
            {
                todosListBox.Items.Add(todo); // relies on TodoItem.ToString()
            }

            ClearDetails();
        }

        private void ClearDetails()
        {
            titleTextBlock.Text = "";
            dueDateTextBlock.Text = "";
            completedTextBlock.Text = "";
            completedAtTextBlock.Text = "";
            descriptionTextBlock.Text = "";
        }

        private void TodosListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TodoItem? selectedTodo = todosListBox.SelectedItem as TodoItem;

            if (selectedTodo is null)
            {
                ClearDetails();
                return;
            }

            titleTextBlock.Text = selectedTodo.Title;
            dueDateTextBlock.Text = selectedTodo.DueDate.ToShortDateString();
            descriptionTextBlock.Text = selectedTodo.Description ?? "";
            completedTextBlock.Text = selectedTodo.IsCompleted ? "Yes" : "No";
            completedAtTextBlock.Text = selectedTodo.CompletedAt == null ? "-" : selectedTodo.CompletedAt.Value.ToString("g");
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddTodoWindow addWindow = new AddTodoWindow();
            addWindow.Owner = this;

            bool? result = addWindow.ShowDialog();
            if (result != true)
            {
                return;
            }

            try
            {
                _todoService.AddTodo(addWindow.TodoTitle, addWindow.TodoDescription, addWindow.TodoDueDate);
                RefreshTodos();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Invalid", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Onverwachte fout", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CompleteButton_Click(object sender, RoutedEventArgs e)
        {
            TodoItem? selectedTodo = todosListBox.SelectedItem as TodoItem;

            if (selectedTodo is null)
            {
                MessageBox.Show("Selecteer eerst een item in de lijst.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _todoService.CompleteTodo(selectedTodo);
                RefreshTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            TodoItem? selectedTodo = todosListBox.SelectedItem as TodoItem;

            if (selectedTodo is null)
            {
                MessageBox.Show("Selecteer eerst een item in de lijst.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _todoService.DeleteTodo(selectedTodo);
                RefreshTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshTodos();
        }


    }
}
