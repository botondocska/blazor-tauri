// Services/CurrencyService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class DataInterBankBAndPService : TauriService
{
    public DataInterBankBAndPService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public async Task<(List<DataInterBankBAndP>? Data, string? Error)> GetAsync() =>
        await Invoke<List<DataInterBankBAndP>>("get_data_inter_bank_b_and_ps");
    public async Task<(DataInterBankBAndP? Data, string? Error)> GetAsync(long id) =>
        await Invoke<DataInterBankBAndP>("get_data_inter_bank_b_and_p", new { id });
    public async Task<(long? Data, string? Error)> InsertAsync(DataInterBankBAndP dataInterBankBAndP) =>
        await Invoke<long>("insert_data_inter_bank_b_and_p", new { dto = Serialize(dataInterBankBAndP) });
    public async Task<string?> UpdateAsync(DataInterBankBAndP dataInterBankBAndP) =>
        await InvokeVoid("update_data_inter_bank_b_and_p", new { dto = Serialize(dataInterBankBAndP) });
    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_data_inter_bank_b_and_p", new { id });
    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_data_inter_bank_b_and_ps_to_csv", new { path = filePath });
    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_data_inter_bank_b_and_ps_from_csv", new { path = filePath });
    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}