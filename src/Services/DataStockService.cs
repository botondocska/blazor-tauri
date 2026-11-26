// Services/CurrencyService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class DataStockService : TauriService
{
    public DataStockService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public async Task<(List<DataStock>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<DataStock>>("get_data_stocks");
    public async Task<(DataStock? Data, string? Error)> GetAsync(long id) =>
        await Invoke<DataStock>("get_data_stock_by_id", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(DataStock stock) =>
        await Invoke<long>("insert_data_stock", new { dto = Serialize(stock) });
    public async Task<string?> UpdateAsync(DataStock stock) =>
        await InvokeVoid("update_data_stock", new { dto = Serialize(stock) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_data_stock", new { id });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_data_stocks_from_csv", new { path = filePath });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_data_stocks_to_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}