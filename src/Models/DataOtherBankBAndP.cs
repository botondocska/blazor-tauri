namespace BlazorTauri.Models;
public class DataOtherBankBAndP
{
    public long Id { get; set; }
    public string BankToBank { get; set; } = "";
    public DateTime? ValueDate { get; set; }
    public string PartnerId { get; set; } = "";
    public string RefNum { get; set; } = "";
    public string TransactionType { get; set; } = "";
    public string CurrencyIso { get; set; } = "";
    public double Amount { get; set; }
    public DateTime? MaturityDate { get; set; }
    public string MaturityType { get; set; } = "";
    public string IsDomestic { get; set; } = "";
}