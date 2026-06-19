using System.IO;
using System.Windows;
using LE_06_03wpf.ViewModels;
using Microsoft.Win32;

namespace LE_06_03wpf;

public partial class MainWindow : Window
{
    private MainWindowViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainWindowViewModel();
        this.DataContext = _viewModel;
    }

    public void BtnCalculate_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.CalculateTotal();
    }

    public void BtnSaveInvoice_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog saveFileDialog = new SaveFileDialog();
        saveFileDialog.Filter = "Textdateien (*.txt)|*.txt|Alle Dateien (*.*)|*.*";
        saveFileDialog.FileName = $"Rechnung_{_viewModel.CustomerNumber}";

        if (saveFileDialog.ShowDialog() == true)
        {
            string invoiceText = _viewModel.SaveInvoice();
            File.WriteAllText(saveFileDialog.FileName, invoiceText);
            
            MessageBox.Show("Rechnung erfolgreich angelegt", "Erfolgreich", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}