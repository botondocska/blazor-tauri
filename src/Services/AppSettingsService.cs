using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class AppSettingsService : TauriService
{
    public AppSettingsService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }

    public async Task<(AppSettings? Data, string? Error)> GetAsync(long id) =>
        await Invoke<AppSettings>("get_app_settings_by_id", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(AppSettings appSettings) =>
        await Invoke<long>("insert_app_settings", new { dto = Serialize(appSettings) });
    public async Task<string?> UpdateAsync(AppSettings appSettings) =>
        await InvokeVoid("update_app_settings", new { dto = Serialize(appSettings) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_app_settings", new { id });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}