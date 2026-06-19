using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace LE_06_03wpf.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private string _customerName = string.Empty;
    private string _customerNumber = string.Empty;
    private string _companyName = "WPFBau";
    private string _itemName = string.Empty;
    private int _quantity;
    private decimal _pricePerUnit;
    private string _totalResult = "Gesamtpreis (inkl. 20% MwSt.): 0,00 €";

    public string CustomerName
    {
        get => _customerName;
        set { _customerName = value; OnPropertyChanged(); }
    }

    public string CustomerNumber
    {
        get => _customerNumber;
        set { _customerNumber = value; OnPropertyChanged(); }
    }

    public string CompanyName
    {
        get => _companyName;
        set { _companyName = value; OnPropertyChanged(); }
    }

    public string ItemName
    {
        get => _itemName;
        set { _itemName = value; OnPropertyChanged(); }
    }

    public int Quantity
    {
        get => _quantity;
        set { _quantity = value; OnPropertyChanged(); }
    }

    public decimal PricePerUnit
    {
        get => _pricePerUnit;
        set { _pricePerUnit = value; OnPropertyChanged(); }
    }

    public string TotalResult
    {
        get => _totalResult;
        set { _totalResult = value; OnPropertyChanged(); }
    }

    public void CalculateTotal()
    {
        if (!CustomerNumber.StartsWith("KU-"))
        {
            MessageBox.Show("Die Kundennummer muss mit 'KU-' beginnen!", "Validierungsfehler", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        decimal netTotal = Quantity * PricePerUnit;
        decimal grossTotal = netTotal * 1.2m;

        TotalResult = $"Gesamtpreis (inkl. 20% MwSt.): {grossTotal:C}";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public string SaveInvoice()
    {
        string invoiceLayout = $"RECHNUNG - {CompanyName}\n" +
                               $"----------------------------------------\n" +
                               $"Kundenname:    {CustomerName}\n" +
                               $"Kundennummer:  {CustomerNumber}\n" +
                               $"Artikel:       {ItemName}\n" +
                               $"Anzahl:        {Quantity}\n" +
                               $"Einzelpreis:   {PricePerUnit:C}\n" +
                               $"----------------------------------------\n" +
                               $"{TotalResult}";
        return invoiceLayout;
    }
}