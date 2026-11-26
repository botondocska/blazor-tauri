// Services/DataSwapService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class DataSwapService : TauriService
{
    public DataSwapService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public async Task<(List<DataSwap>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<DataSwap>>("get_data_swaps");
    public async Task<(DataSwap? Data, string? Error)> GetAsync(long id) =>
        await Invoke<DataSwap>("get_data_swap_by_id", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(DataSwap swap) =>
        await Invoke<long>("insert_data_swap", new { dto = Serialize(swap) });
    public async Task<string?> UpdateAsync(DataSwap swap) =>
        await InvokeVoid("update_data_swap", new { dto = Serialize(swap) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_data_swap", new { id });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_data_swaps_from_csv", new { path = filePath });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_data_swaps_to_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}