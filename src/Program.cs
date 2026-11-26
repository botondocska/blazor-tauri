using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Text.Json;
using BlazorTauri;
using BlazorTauri.Services;
using Radzen;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton(sp => new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    PropertyNameCaseInsensitive = true,
});
builder.Services.AddRadzenComponents();
builder.Services.AddSingleton<AppSettingsService>();
builder.Services.AddScoped<CurrencyCalculationService>();
builder.Services.AddScoped<EnumService>();
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<CurrencyService>();
builder.Services.AddScoped<RateService>();
builder.Services.AddScoped<ForeignExchangeHolidayService>();
builder.Services.AddScoped<PartnerService>();
builder.Services.AddScoped<DataInterBankBAndPService>();
builder.Services.AddScoped<DataOtherBankBAndPService>();
builder.Services.AddScoped<DataSecurityService>();
builder.Services.AddScoped<DataStockService>();
builder.Services.AddScoped<DataSpotService>();
builder.Services.AddScoped<DataForwardService>();
builder.Services.AddScoped<DataSwapService>();
builder.Services.AddScoped<CFsService>();


await builder.Build().RunAsync();
