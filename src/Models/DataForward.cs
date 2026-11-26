namespace BlazorTauri.Models;
public class DataForward
{
    public long Id { get; set; }
    public string EventType { get; set; } = "";
    public DateOnly ValueDate { get; set; }
    public string BoughtCurrencyIso { get; set; } = "";
    public double BuyAmount { get; set; }
    public string SoldCurrencyIso { get; set; } = "";
    public double SellAmount { get; set; }
    public string PartnerId { get; set; } = "";
    public string IsDomestic { get; set; } = "";
    public string BankToBank { get; set; } = "";
    public string? RefNum { get; set; }
    public string Otc { get; set; } = "";
    public string MaturityType { get; set; } = "";
    public double OptionFee { get; set; }
    public string TransactionType { get; set; } = "";
    public string SpotType { get; set; } = "";
    public string TransactionCompound { get; set; } = "";
    public string TechnFlag { get; set; } = "";
    public string MarginAccount { get; set; } = "";
    public DateTime? TimeStamp { get; set; }
}