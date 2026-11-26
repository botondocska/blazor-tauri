// Services/DataSpotService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class CFsService : TauriService
{
    public CFsService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public async Task<(List<FXTransaction>? Data, string? Error)> GetFXTransactions(DateOnly reportDate) =>
        await Invoke<List<FXTransaction>>("get_fx_transactions", new { reportDate });
    public async Task<string?> ExportFXTransactionsToCsvAsync(DateOnly reportDate, string path) =>
        await InvokeVoid("export_fx_transactions_to_csv", new { reportDate, path });

    public async Task<(List<ReportStock>? Data, string? Error)> GetReportStocksByNationalIdentity(bool isDomestic) =>
        await Invoke<List<ReportStock>>("get_report_stocks", new { isDomestic });

    public async Task<string?> ExportReportStocksToCsvAsync(bool isDomestic,string path) =>
        await InvokeVoid("export_report_stocks_to_csv", new { isDomestic, path });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}

