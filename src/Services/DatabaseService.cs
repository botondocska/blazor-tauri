using Microsoft.JSInterop;
using System.Text.Json;

namespace BlazorTauri.Services;

file class ConnectDatabaseRequest { public string DbPath { get; set; } = ""; }
file class RemoveDbPathRequest { public string DbPath { get; set; } = ""; }
file class CreateDatabaseRequest { public string FolderPath { get; set; } = ""; }

public class DatabaseService : TauriService
{
    public DatabaseService(IJSRuntime js, JsonSerializerOptions json) : base(js, json) { }
    public bool IsDatabaseConnected { get; private set; }
    public event Action? OnChange;
    public void SetDatabaseConnected(bool connected)
    {
        IsDatabaseConnected = connected;
        OnChange?.Invoke();
    }
    public async Task<(bool? Data, string? Error)> IsDatabaseConnectedAsync() =>
        await Invoke<bool>("is_database_connected");
    public async Task<(string? Path, string? Error)> CreateAsync(string folderPath) =>
        await Invoke<string>("create_database", new CreateDatabaseRequest { FolderPath = folderPath });

    public async Task<(ulong? Data, string? Error)> ConnectAsync(string path) =>
        await Invoke<ulong>("connect_database", new ConnectDatabaseRequest { DbPath = path });

    public async Task<(List<string>? Data, string? Error)> GetOrInitDbPathsAsync() =>
        await Invoke<List<string>>("get_or_init_db_paths");

    public async Task<(List<string>? Data, string? Error)> GetSavedPathsAsync() =>
        await Invoke<List<string>>("get_saved_db_paths");

    public async Task<(string? Data, string? Error)> GetDefaultFolderAsync() =>
        await Invoke<string>("get_default_db_folder");

    public async Task<string?> RemovePathAsync(string path) =>
        await InvokeVoid("remove_db_path", new RemoveDbPathRequest { DbPath = path });

    public async Task<string?> PickFolderAsync()
    {
        try
        {
            return await Js.InvokeAsync<string?>("window.__TAURI__.dialog.open", new { directory = true });
        }
        catch (JSException) { return null; }
    }

    public async Task<string?> PickFileAsync(string? title = null, (string Name, string[] Extensions)[]? filters = null)
    {
        try
        {
            var options = new
            {
                title,
                filters = filters?.Select(f => new { name = f.Name, extensions = f.Extensions }).ToArray()
            };
            return await Js.InvokeAsync<string?>("window.__TAURI__.dialog.open", options);
        }
        catch (JSException) { return null; }
    }

    public async Task<string?> PickSaveFileAsync(string? defaultFileName = null, (string Name, string[] Extensions)[]? filters = null)
    {
        try
        {
            var options = new
            {
                defaultPath = defaultFileName,
                filters = filters?.Select(f => new { name = f.Name, extensions = f.Extensions }).ToArray()
            };
            return await Js.InvokeAsync<string?>("window.__TAURI__.dialog.save", options);
        }
        catch (JSException) { return null; }
    }
}