namespace BlazorTauri.Models;
public class DataSecurity
{
    public long Id { get; set; }
    public DateOnly ValueDate { get; set; }
    public string TransactionType { get; set; } = "";
    public string IsDomestic { get; set; } = "";
    public string CurrencyIso { get; set; } = "";
    public string SecurityType { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string MaturityType { get; set; } = "";
    public double Amount { get; set; }
    public DateOnly MaturityDate { get; set; }
    public string? RefNum { get; set; }
}