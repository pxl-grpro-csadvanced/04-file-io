using StudentManager.Application;
using StudentManager.Infrastructure;
using System.Windows;

namespace StudentManager.UI;

public partial class MainWindow : Window
{
    private readonly StudentService _service;

    public MainWindow()
    {
        InitializeComponent();

        StudentCsvRepository repository = new StudentCsvRepository();
        _service = new StudentService(repository);

        RefreshList();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _service.AddStudent(firstNameBox.Text, lastNameBox.Text);
            RefreshList();
            MessageBox.Show("Student toegevoegd!");
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ongeldige invoer", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Fout", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Er ging iets mis:\n" + ex.Message, "Onverwachte fout", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RefreshList()
    {
        studentListBox.ItemsSource = null;
        studentListBox.ItemsSource = _service.GetAllStudents();
    }
}