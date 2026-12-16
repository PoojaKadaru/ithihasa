using System.Text.Json;
using Microsoft.JSInterop;

namespace Ithihasa.Services;

public class BrowserStorage(IJSRuntime js)
{
    public async Task<T?> GetAsync<T>(string key)
    {
        var raw = await js.InvokeAsync<string?>("localStorage.getItem", key);
        return string.IsNullOrEmpty(raw) ? default : JsonSerializer.Deserialize<T>(raw, Json.Options);
    }

    public ValueTask SetAsync<T>(string key, T value) =>
        js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value, Json.Options));

    public ValueTask RemoveAsync(string key) => js.InvokeVoidAsync("localStorage.removeItem", key);
}
