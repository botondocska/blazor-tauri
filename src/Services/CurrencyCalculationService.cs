using BlazorTauri.Models;
namespace BlazorTauri.Services;
public class CurrencyCalculationService 
{
    private readonly RateService _rateService;
    IEnumerable<Rate>? _rates;

    public CurrencyCalculationService(RateService rateService)
    {
        _rateService = rateService;
    }
    public async Task<(double BuyAmountInUsd, double SellAmountInUsd, double RateDifference, string? Error)> CalculateAllAsync(
        double buyAmount, Currency boughtCurrency,
        double sellAmount, Currency soldCurrency)
    {
        var (buyInUsd, buyError) = await ToUsd(buyAmount, boughtCurrency);
        if (buyError is not null) return (0, 0, 0, buyError);

        var (sellInUsd, sellError) = await ToUsd(sellAmount, soldCurrency);
        if (sellError is not null) return (0, 0, 0, sellError);

        var (rate, rateError) = await CalculateRateDifference(buyAmount, boughtCurrency, sellAmount, soldCurrency);
        if (rateError is not null) return (0, 0, 0, rateError);

        return (buyInUsd, sellInUsd, rate, null);
    }

    public async Task<(double Amount, string? Error)> ToUsd(double amount, Currency currency)
    {
        (_rates, _) = await _rateService.GetAllAsync();
        if (currency.Iso == "USD") return (amount, null);

        var rate = _rates?.FirstOrDefault(r => r.CurrencyIso == currency.Iso);
        if (rate == null) return (0, $"Nem található árfolyam a következő devizához: {currency.Iso}");

        var usdRate = _rates?.FirstOrDefault(r => r.CurrencyIso == "USD");
        if (usdRate == null) return (0, "Nem található USD árfolyam az adatbázisban");

        double amountInHuf = amount * currency.NpjUnit * rate.ExchangeRate / rate.Unit;
        return (amountInHuf / (usdRate.ExchangeRate / usdRate.Unit), null);
    }
    public async Task<(double Rate, string? Error)> CalculateRateDifference(double buyAmount, Currency boughtCurrency, double sellAmount, Currency soldCurrency)
    {
        (_rates, _) = await _rateService.GetAllAsync();
        double buyAmountHuf = ToHuf(buyAmount, boughtCurrency);
        if (buyAmountHuf == 0) return (0, $"Nem található árfolyam a következő devizához: {boughtCurrency.Iso}");

        double sellAmountHuf = ToHuf(sellAmount, soldCurrency);
        if (sellAmountHuf == 0) return (0, $"Nem található árfolyam a következő devizához: {soldCurrency.Iso}");

        return (Math.Abs(buyAmountHuf - sellAmountHuf) / ((buyAmountHuf + sellAmountHuf) / 2), null);
    }
    public double ToHuf(double amount, Currency currency)
    {
        var rate = _rates?.FirstOrDefault(r => r.CurrencyIso == currency.Iso);
        if (rate == null) return 0;

        return amount * rate.NpjUnit * rate.ExchangeRate / rate.Unit / 1000000;
    }
}
