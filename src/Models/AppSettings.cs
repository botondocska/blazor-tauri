namespace BlazorTauri.Models;
public class AppSettings
{
    public long Id { get; set; }
    public DateOnly ReportDate { get; set; }
    public DateOnly NextReportDate { get; set; }
    public string BankId { get; set; } = "";
    public string BankName { get; set; } = "";
    public double BaseEquity { get; set; }
    public double MaxRateDiff { get; set; }
    public double MaxRateChangeDiff { get; set; } 
    public string ProcessState { get; set; } = "";
}