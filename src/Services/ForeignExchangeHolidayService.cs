using Microsoft.JSInterop;
using System.Text.Json;
using BlazorTauri.Models;

namespace BlazorTauri.Services;

public class ForeignExchangeHolidayService : TauriService
{
    public ForeignExchangeHolidayService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }

    public async Task<(List<ForeignExchangeHoliday>? Data, string? Error)> GetAllAsync() =>
        await Invoke<List<ForeignExchangeHoliday>>("get_foreign_exchange_holidays");

    public async Task<(ForeignExchangeHoliday? Data, string? Error)> GetAsync(long id) =>
        await Invoke<ForeignExchangeHoliday>("get_foreign_exchange_holiday", new { id });

    public async Task<(long? Data, string? Error)> InsertAsync(ForeignExchangeHoliday foreignExchangeHoliday) =>
        await Invoke<long>("insert_foreign_exchange_holiday", new { dto = Serialize(foreignExchangeHoliday) });

    public async Task<string?> UpdateAsync(ForeignExchangeHoliday foreignExchangeHoliday) =>
        await InvokeVoid("update_foreign_exchange_holiday", new { dto = Serialize(foreignExchangeHoliday) });

    public async Task<string?> DeleteAsync(long id) =>
        await InvokeVoid("delete_foreign_exchange_holiday", new { id });
    public async Task<(List<ForeignExchangeHoliday>? Data, string? Error)> GetHolidaysForCurrencyAsync(string iso) =>
        await Invoke<List<ForeignExchangeHoliday>>("get_holidays_for_currency", new { iso });

    private JsonElement Serialize<T>(T value) =>
        JsonSerializer.SerializeToElement(value, Json);
}