// Services/CurrencyService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class RateService : TauriService
{
    public RateService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }

    public async Task<(List<Rate>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<Rate>>("get_rates");
    public async Task<(Rate? Data, string? Error)> GetAsync(long id) =>
        await Invoke<Rate>("get_rate", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(Rate rate) =>
        await Invoke<long>("insert_rate", new { dto = Serialize(rate) });
    public async Task<string?> UpdateAsync(Rate rate) =>
        await InvokeVoid("update_rate", new { dto = Serialize(rate) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_rate", new { id });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_rates_from_csv", new { path = filePath });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_rates_to_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}