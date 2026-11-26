// Services/CurrencyService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class CurrencyService : TauriService
{
    public CurrencyService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }

    public async Task<(List<Currency>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<Currency>>("get_currencies");
    public async Task<(List<string>? Data, string? Error)> GetCurrencyIsosAsync() =>
        await Invoke<List<string>>("get_currency_isos");
    public async Task<(Currency? Data, string? Error)> GetAsync(long id) =>
        await Invoke<Currency>("get_currency", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(Currency currency) =>
        await Invoke<long>("insert_currency", new { dto = Serialize(currency) });
    public async Task<string?> UpdateAsync(Currency currency) =>
        await InvokeVoid("update_currency", new { dto = Serialize(currency) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_currency", new { id });
    public async Task<(List<long>? Data, string? Error)> InsertAllAsync(List<Currency> currencies) =>
        await Invoke<List<long>>("insert_currencies", new { dto_list = Serialize(currencies) });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_currencies_from_csv", new { path = filePath });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_currencies_to_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}