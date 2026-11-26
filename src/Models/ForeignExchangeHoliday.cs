namespace BlazorTauri.Models;
public class ForeignExchangeHoliday
{
    public long Id { get; set; }
    public string CurrencyIso { get; set; } = "";
    public string Holiday { get; set; } = "";
}