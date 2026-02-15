namespace ReceiptScannerApp.ApiService.Model;

public class Receipt
{
    public List<Item> Items { get; set; } = [];
    public decimal Total { get; set; }
}