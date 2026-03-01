using System;
using System.Windows;

namespace TodoManager.WPF
{
    public partial class AddTodoWindow : Window
    {
        public string TodoTitle { get; private set; } = "";
        public string? TodoDescription { get; private set; }
        public DateTime TodoDueDate { get; private set; }

        public AddTodoWindow()
        {
            InitializeComponent();

            DueDatePicker.SelectedDate = DateTime.Today;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            this.TodoTitle = TitleTextBox.Text;
            this.TodoDescription = DescriptionTextBox.Text;
            this.TodoDueDate = DueDatePicker.SelectedDate!.Value;

            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
