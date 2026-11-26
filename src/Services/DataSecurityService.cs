// Services/DataSecurityService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class DataSecurityService : TauriService
{
    public DataSecurityService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public async Task<(List<DataSecurity>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<DataSecurity>>("get_data_securities");
    public async Task<(DataSecurity? Data, string? Error)> GetAsync(long id) =>
        await Invoke<DataSecurity>("get_data_security", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(DataSecurity security) =>
        await Invoke<long>("insert_data_security", new { dto = Serialize(security) });
    public async Task<string?> UpdateAsync(DataSecurity security) =>
        await InvokeVoid("update_data_security", new { dto = Serialize(security) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_data_security", new { id });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_data_securities_from_csv", new { path = filePath });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_data_securities_to_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}