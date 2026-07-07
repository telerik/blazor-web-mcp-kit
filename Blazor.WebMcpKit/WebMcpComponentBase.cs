using System.Reflection;
using Blazor.WebMcpKit.Builder;
using Blazor.WebMcpKit.Services;
using Microsoft.AspNetCore.Components;

namespace Blazor.WebMcpKit;

/// <summary>
/// Base class for Blazor components that expose WebMCP tools.
/// Automatically registers all methods decorated with <see cref="WebMcpToolAttribute"/>
/// on component render and unregisters them on disposal.
/// </summary>
/// <example>
/// <code>
/// @page "/shop"
/// @inherits WebMcpComponentBase
/// @using Blazor.WebMcpKit.Attributes
///
/// @code {
///     [WebMcpTool("get_products", Description = "Lists available products.", ReadOnly = true)]
///     public string GetProducts()
///     {
///         return JsonSerializer.Serialize(_products);
///     }
/// }
/// </code>
/// </example>
public abstract class WebMcpComponentBase : ComponentBase, IAsyncDisposable
{
    /// <summary>
    /// Gets the WebMCP registry service for programmatic tool registration.
    /// Injected automatically by the framework.
    /// </summary>
    [Inject]
    protected IWebMcpRegistry WebMcpRegistry { get; set; } = default!;

    private readonly HashSet<string> _registeredTools = [];
    private bool _registered;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && !_registered)
        {
            await RegisterAttributeToolsAsync();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    private async Task RegisterAttributeToolsAsync()
    {
        _registered = true;

        var methods = GetType().GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (var method in methods)
        {
            var toolAttr = method.GetCustomAttribute<WebMcpToolAttribute>();
            if (toolAttr is null) continue;

            var definition = WebMcpSchemaBuilder.Build(method, toolAttr, ToolInvoker.CreateToolExecutor(method, this, toolAttr.Name));
            await WebMcpRegistry.RegisterToolAsync(definition);
            _registeredTools.Add(definition.Name);
        }
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var name in _registeredTools)
            await WebMcpRegistry.UnregisterToolAsync(name);

        _registeredTools.Clear();

        GC.SuppressFinalize(this);
    }
}
