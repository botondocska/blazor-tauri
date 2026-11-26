using Microsoft.JSInterop;
using System.Text.Json;

namespace BlazorTauri.Services;

public class EnumService : TauriService
{
    public EnumService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }

    public async Task<(List<string>? Data, string? Error)> GetMnbStandardValuesAsync() =>
        await Invoke<List<string>>("get_mnb_standard_values");

    public async Task<(List<string>? Data, string? Error)> GetBankToBankValuesAsync() =>
        await Invoke<List<string>>("get_bank_to_bank_values");

    public async Task<(List<string>? Data, string? Error)> GetIsDomesticValuesAsync() =>
        await Invoke<List<string>>("get_is_domestic_values");

    public async Task<(List<string>? Data, string? Error)> GetTransactionTypeValuesAsync() =>
        await Invoke<List<string>>("get_transaction_type_values");

    public async Task<(List<string>? Data, string? Error)> GetTransactionCompoundValuesAsync() =>
        await Invoke<List<string>>("get_transaction_compound_values");

    public async Task<(List<string>? Data, string? Error)> GetTechnFlagValuesAsync() =>
        await Invoke<List<string>>("get_techn_flag_values");

    public async Task<(List<string>? Data, string? Error)> GetMarginAccountValuesAsync() =>
        await Invoke<List<string>>("get_margin_account_values");

    public async Task<(List<string>? Data, string? Error)> GetMaturityTypeValuesAsync() =>
        await Invoke<List<string>>("get_maturity_type_values");

    public async Task<(List<string>? Data, string? Error)> GetOtcValuesAsync() =>
        await Invoke<List<string>>("get_otc_values");

    public async Task<(List<string>? Data, string? Error)> GetSpotTypeEnumValuesAsync() =>
        await Invoke<List<string>>("get_spot_type_values");

    public async Task<(List<string>? Data, string? Error)> GetDepositTransactionTypeValuesAsync() =>
        await Invoke<List<string>>("get_deposit_transaction_type_values");

    public async Task<(List<string>? Data, string? Error)> GetDepositMaturityTypeValuesAsync() =>
        await Invoke<List<string>>("get_deposit_maturity_type_values");

    public async Task<(List<string>? Data, string? Error)> GetForwardEventTypeValuesAsync() =>
        await Invoke<List<string>>("get_forward_event_type_values");

    public async Task<(List<string>? Data, string? Error)> GetForwardMaturityTypeValuesAsync() =>
        await Invoke<List<string>>("get_forward_maturity_type_values");

    public async Task<(List<string>? Data, string? Error)> GetSecurityTransactionTypeValuesAsync() =>
        await Invoke<List<string>>("get_security_transaction_type_values");

    public async Task<(List<string>? Data, string? Error)> GetSecuritySecurityTypeValuesAsync() =>
        await Invoke<List<string>>("get_security_security_type_values");

    public async Task<(List<string>? Data, string? Error)> GetSecurityIssuerValuesAsync() =>
        await Invoke<List<string>>("get_security_issuer_values");
    
    public async Task<(List<string>? Data, string? Error)> GetSecurityMaturityTypeValuesAsync() =>
        await Invoke<List<string>>("get_security_maturity_type_values");

    public async Task<(List<string>? Data, string? Error)> GetStockStockTitleValuesAsync() =>
        await Invoke<List<string>>("get_stock_stock_title_values");

    public async Task<(List<string>? Data, string? Error)> GetSwapSwsTypeValuesAsync() =>
        await Invoke<List<string>>("get_swap_sws_type_values");
    public async Task<(List<string>? Data, string? Error)> GetSwapSwtTypeValuesAsync() =>
        await Invoke<List<string>>("get_swap_swt_type_values");
}