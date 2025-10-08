namespace ConsoleApp1;

public class VendingMachine
{
    public List<Product> Products { get; set; } = new();
    public List<Coin> Coins { get; set; } = new();
    public decimal CurrentBalance { get; set; }
}