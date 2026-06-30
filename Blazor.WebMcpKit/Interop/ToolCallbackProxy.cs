using System.Text.Json;
using Microsoft.JSInterop;

namespace Blazor.WebMcpKit.Interop;

internal sealed class ToolCallbackProxy
{
    private readonly Func<JsonElement, Task<string>> _handler;

    public ToolCallbackProxy(Func<JsonElement, Task<string>> handler)
    {
        _handler = handler;
    }

    [JSInvokable]
    public async Task<string> InvokeToolAsync(string argsJson)
    {
        using var doc = JsonDocument.Parse(argsJson);
        var root = doc.RootElement.Clone();
        return await _handler(root);
    }
}
