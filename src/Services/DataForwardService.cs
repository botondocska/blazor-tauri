// Services/CurrencyService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class DataForwardService : TauriService
{
    public DataForwardService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public async Task<(List<DataForward>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<DataForward>>("get_data_forwards");
    public async Task<(DataForward? Data, string? Error)> GetAsync(long id) =>
        await Invoke<DataForward>("get_data_forward", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(DataForward forward) =>
        await Invoke<long>("insert_data_forward", new { dto = Serialize(forward) });
    public async Task<string?> UpdateAsync(DataForward forward) =>
        await InvokeVoid("update_data_forward", new { dto = Serialize(forward) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_data_forward", new { id });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_data_forwards_from_csv", new { path = filePath });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_data_forwards_to_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}