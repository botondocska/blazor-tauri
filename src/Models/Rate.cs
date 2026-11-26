namespace BlazorTauri.Models;
public class Rate
{
    public long Id { get; set; }
    public string CurrencyIso { get; set; } = "";
    public double ExchangeRate { get; set; }
    public long Unit { get; set; }
    public long NpjUnit { get; set; }
}