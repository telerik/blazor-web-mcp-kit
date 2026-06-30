namespace Blazor.WebMcpKit;

/// <summary>
/// Excludes a parameter from the JSON Schema when building WebMCP tools.
/// Use this for injected services, internal dependencies, or framework types
/// like CancellationToken that shouldn't be exposed to AI agents.
/// </summary>
/// <example>
/// <code>
/// [WebMcpTool("search_products", Description = "Searches the product catalog.")]
/// public async Task&lt;string&gt; SearchProducts(
///     [WebMcpParam("Search query", Required = true)] string query,
///     [WebMcpIgnore] IProductService productService,
///     [WebMcpIgnore] CancellationToken ct = default)
/// {
///     var results = await productService.SearchAsync(query, ct);
///     return JsonSerializer.Serialize(results);
/// }
/// </code>
/// </example>
[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class WebMcpIgnoreAttribute : Attribute { }
