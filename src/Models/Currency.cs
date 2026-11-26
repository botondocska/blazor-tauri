namespace BlazorTauri.Models;
public class Currency
{
    public long Id { get; set; }
    public string Iso { get; set; } = "";
    public string Description { get; set; } = "";
    public double Unit { get; set; }
    public double NpjUnit { get; set; }
    public string MnbStandard { get; set; } = "";
    public string DownloadKey { get; set; } = "";
    public double DownloadUnit { get; set; }
}