// Services/DataSpotService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class DataSpotService : TauriService
{
    public DataSpotService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public async Task<(List<DataSpot>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<DataSpot>>("get_data_spots");
    public async Task<(DataSpot? Data, string? Error)> GetAsync(long id) =>
        await Invoke<DataSpot>("get_data_spot_by_id", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(DataSpot spot) =>
        await Invoke<long>("insert_data_spot", new { dto = Serialize(spot) });
    public async Task<string?> UpdateAsync(DataSpot spot) =>
        await InvokeVoid("update_data_spot", new { dto = Serialize(spot) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_data_spot", new { id });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_data_spots_from_csv", new { path = filePath });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_data_spots_to_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}