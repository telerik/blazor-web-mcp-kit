using Blazor.WebMcpKit.Infrastructure;
using Microsoft.JSInterop;

namespace Blazor.WebMcpKit.Interop;

internal sealed class WebMcpJsInterop : IAsyncDisposable
{
    private readonly IJSRuntime _js;
    private IJSObjectReference? _module;

    public WebMcpJsInterop(IJSRuntime js)
    {
        _js = js;
    }

    public async Task RegisterToolAsync(
        WebMcpToolDefinition definition,
        DotNetObjectReference<ToolCallbackProxy> dotNetCallback,
        CancellationToken ct = default)
    {
        var module = await GetModuleAsync(ct);

        var payload = new
        {
            name = definition.Name,
            description = definition.Description,
            inputSchema = definition.InputSchema,
            annotations = new
            {
                readOnlyHint = definition.Annotations.ReadOnlyHint,
                untrustedContentHint = definition.Annotations.UntrustedContentHint
            },
            exposedTo = definition.ExposedTo
        };

        await module.InvokeVoidAsync("registerTool", ct, payload, dotNetCallback);
    }

    public async Task UnregisterToolAsync(string name, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("unregisterTool", ct, name);
        }
        catch (Exception ex) when (ex is JSDisconnectedException or TaskCanceledException)
        {
            // Circuit is already gone (e.g. page refresh / navigation).
            // The JS side has been torn down, so there is nothing left to unregister.
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null) return;

        try
        {
            await _module.DisposeAsync();
        }
        catch (Exception ex) when (ex is JSDisconnectedException or TaskCanceledException)
        {
            // Circuit is already gone (e.g. page refresh / navigation).
            // The JS side has been torn down, so there is nothing left to unregister.
        }
        finally
        {
            _module = null;
        }
    }

    private async ValueTask<IJSObjectReference> GetModuleAsync(CancellationToken ct = default)
    {
        _module ??= await _js.InvokeAsync<IJSObjectReference>("import", ct, "./_content/Blazor.WebMcpKit/blazor-webmcp.js");
        return _module;
    }
}
