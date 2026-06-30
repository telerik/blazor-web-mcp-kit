using Blazor.WebMcpKit.Interop;
using Microsoft.JSInterop;

namespace Blazor.WebMcpKit.Services;

internal sealed class WebMcpRegistry : IWebMcpRegistry, IAsyncDisposable
{
    private readonly WebMcpJsInterop _interop;
    private readonly Dictionary<string, DotNetObjectReference<ToolCallbackProxy>> _refs = [];

    public WebMcpRegistry(IJSRuntime js)
    {
        _interop = new WebMcpJsInterop(js);
    }

    public async Task RegisterToolAsync(WebMcpToolDefinition definition, CancellationToken ct = default)
    {
        if (_refs.TryGetValue(definition.Name, out var existing))
        {
            await _interop.UnregisterToolAsync(definition.Name);
            existing.Dispose();
        }

        var proxy = new ToolCallbackProxy(definition.Execute);
        var dotNetRef = DotNetObjectReference.Create(proxy);
        _refs[definition.Name] = dotNetRef;

        await _interop.RegisterToolAsync(definition, dotNetRef, ct);
    }

    public async Task UnregisterToolAsync(string toolName)
    {
        if (!_refs.TryGetValue(toolName, out var dotNetRef))
        {
            return;
        }

        await _interop.UnregisterToolAsync(toolName);
        dotNetRef.Dispose();
        _refs.Remove(toolName);
    }

    public async ValueTask DisposeAsync()
    {
        await _interop.DisposeAsync();

        foreach (var dotNetRef in _refs.Values)
        {
            dotNetRef.Dispose();
        }

        _refs.Clear();
    }
}
