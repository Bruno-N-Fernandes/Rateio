using System.Text.Json;
using Microsoft.JSInterop;
using Rateio.Models;

namespace Rateio.Services;

public sealed class LocalStore(IJSRuntime js)
{
    private IJSObjectReference? module;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public async Task<AppData> LoadAsync()
    {
        module ??= await js.InvokeAsync<IJSObjectReference>("import", "./js/storage.js");
        var json = await module.InvokeAsync<string?>("load");
        if (string.IsNullOrWhiteSpace(json)) return new AppData();
        try { return JsonSerializer.Deserialize<AppData>(json, JsonOptions) ?? new AppData(); }
        catch { return new AppData(); }
    }

    public async Task SaveAsync(AppData data)
    {
        module ??= await js.InvokeAsync<IJSObjectReference>("import", "./js/storage.js");
        await module.InvokeVoidAsync("save", JsonSerializer.Serialize(data, JsonOptions));
    }

    public async Task DownloadAsync(string fileName, string contentType, string base64)
    {
        module ??= await js.InvokeAsync<IJSObjectReference>("import", "./js/storage.js");
        await module.InvokeVoidAsync("downloadFile", fileName, contentType, base64);
    }

    public static string Export(AppData data) => JsonSerializer.Serialize(data, JsonOptions);
    public static AppData? Import(string json) => JsonSerializer.Deserialize<AppData>(json, JsonOptions);
}
