// Services/CurrencyService.cs
using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class DataOtherBankBAndPService : TauriService
{
    public DataOtherBankBAndPService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }

    public async Task<(List<DataOtherBankBAndP>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<DataOtherBankBAndP>>("get_data_other_bank_b_and_ps");
    public async Task<(DataOtherBankBAndP? Data, string? Error)> GetAsync(long id) =>
        await Invoke<DataOtherBankBAndP>("get_data_other_bank_b_and_p", new { id });

    public async Task<(long? Data, string? Error)> InsertAsync(DataOtherBankBAndP dataOtherBankBAndP) =>
        await Invoke<long>("insert_data_other_bank_b_and_p", new { dto = Serialize(dataOtherBankBAndP) });

    public async Task<string?> UpdateAsync(DataOtherBankBAndP dataOtherBankBAndP) =>
        await InvokeVoid("update_data_other_bank_b_and_p", new { dto = Serialize(dataOtherBankBAndP) });

    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_data_other_bank_b_and_p", new { id });

    public async Task<string?> ExportToCsvAsync(string filePath) =>
        await InvokeVoid("export_data_other_bank_b_and_ps_to_csv", new { path = filePath });

    public async Task<(List<long>? Data, string? Error)> ImportFromCsvAsync(string filePath) =>
        await Invoke<List<long>>("import_data_other_bank_b_and_ps_from_csv", new { path = filePath });

    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}