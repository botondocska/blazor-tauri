// Services/PartnerService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class PartnerService : TauriService
{
    public PartnerService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }

    public async Task<(List<Partner>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<Partner>>("get_partners");

    public async Task<(Partner? Data, string? Error)> GetAsync(long id) =>
        await Invoke<Partner>("get_partner", new { id });

    public async Task<(List<string>? Data, string? Error)> GetPartnerIdsAsync() =>
        await Invoke<List<string>>("get_partner_ids");

    public async Task<(long? Data, string? Error)> InsertAsync(Partner partner) =>
        await Invoke<long>("insert_partner", new { dto = Serialize(partner) });

    public async Task<string?> UpdateAsync(Partner partner) =>
        await InvokeVoid("update_partner", new { dto = Serialize(partner) });

    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_partner", new { id });

    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_partners_from_csv", new { path = filePath });

    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_partners_to_csv", new { path = filePath });

    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}