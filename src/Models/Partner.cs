namespace BlazorTauri.Models;
public class Partner
{
    public long Id { get; set; }
    public string PartnerId { get; set; } = "";
    public string PartnerName { get; set; } = "";
    public string BankToBank { get; set; } = "";
    public string IsDomestic { get; set; } = "";
    public double Giro { get; set; }
    public string CurrencyIso { get; set; } = "";
    public string Swift { get; set; } = "";
    public string TelephoneNumber { get; set; } = "";
    public string City { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Address { get; set; } = "";
    public string Contact { get; set; } = "";
}