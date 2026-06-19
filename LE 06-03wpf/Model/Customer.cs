namespace LE_06_03wpf.Model;

public class Customer
{
    public string CustomerName { get; set; }
    public string CustomerNumber { get; set; }
    public string CompanyName { get; set; } = "WPFBau";

    public Customer(string customerName, string customerNumber)
    {
        CustomerName = customerName;
        CustomerNumber = customerNumber;
    }
}