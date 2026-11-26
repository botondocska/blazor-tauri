namespace BlazorTauri.Models;
public partial class FXTransaction
{
    //+spot properties
    public DateOnly? ReportDate { get; set; }
    public DateOnly ValueDate { get; set; }
    public string PartnerId { get; set; } = "";
    public string BoughtCurrencyIso { get; set; } = "";
    public double BuyAmount { get; set; }
    public string SoldCurrencyIso { get; set; } = "";
    public double SellAmount { get; set; }
    public string IsDomestic { get; set; } = "";
    public string BankToBank { get; set; } = "";
    public string RefNum { get; set; } = "";
    public string TransactionType { get; set; } = "";
    public string SpotType { get; set; } = "";
    public string TransactionCompound { get; set; } = "";
    public string TechnFlag { get; set; } = "";
    public string MarginAccount { get; set; } = "";
    public TimeOnly? TimeStamp { get; set; }
    //+forward properties
    public string? EventType { get; set; }
    public string? MaturityType { get; set; }
    public double? OptionFee { get; set; }
    //+swap properties
    public DateOnly? MaturityDate { get; set; } 
    public string? SwsType { get; set; }
    public string? Otc { get; set; }
    public double? BuySw { get; set; }
    public double? SellSw { get; set; }
}