
namespace BlazorTauri.Models;
public class DataStock
{
    public long Id { get; set; }
    public DateOnly ValueDate { get; set; }
    public double Amount { get; set; }
    public string IsDomestic { get; set; } = "";
    public string CurrencyIso { get; set; } = "";
    public string StockTitle { get; set; } = "";
}