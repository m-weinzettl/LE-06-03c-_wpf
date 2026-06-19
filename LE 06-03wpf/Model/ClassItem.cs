namespace LE_06_03wpf.Model;

public class ClassItem
{
    public string ItemName { get; set; }
    public int Quantity { get; set; }
    public decimal PricePerUnit { get; set; }

    public ClassItem(string itemName, int quantity, decimal pricePerUnit)
    {
        ItemName = itemName;
        Quantity = quantity;
        PricePerUnit = pricePerUnit;
    }
}