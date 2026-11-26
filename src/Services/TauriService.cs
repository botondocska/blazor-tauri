using Microsoft.JSInterop;
using System.Text.Json;

namespace BlazorTauri.Services;

public abstract class TauriService
{
    protected readonly IJSRuntime Js;
    protected readonly JsonSerializerOptions Json;

    protected TauriService(IJSRuntime js, JsonSerializerOptions json)
    {
        Js = js;
        Json = json;
    }

    protected async Task<(T? Data, string? Error)> Invoke<T>(string command, object? args = null)
    {
        try
        {
            var result = await Js.InvokeAsync<JsonElement>(
                "window.__TAURI__.core.invoke",
                args is null ? [command] : [command, args]
            );
            return (JsonSerializer.Deserialize<T>(result.GetRawText(), Json)!, null);
        }
        catch (JSException ex)
        {
            return (default, ex.Message);
        }
    }

    protected async Task<string?> InvokeVoid(string command, object? args = null)
    {
        try
        {
            await Js.InvokeAsync<object>(
                "window.__TAURI__.core.invoke",
                args is null ? [command] : [command, args]
            );
            return null;
        }
        catch (JSException ex)
        {
            return ex.Message;
        }
    }
}