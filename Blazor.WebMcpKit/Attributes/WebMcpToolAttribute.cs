namespace Blazor.WebMcpKit;

/// <summary>
/// Marks a method as a WebMCP tool that can be invoked by AI agents through the browser's WebMCP API.
/// Tools are automatically registered when the containing component inherits from <see cref="WebMcpComponentBase"/>.
/// </summary>
/// <example>
/// <code>
/// [WebMcpTool("add_to_cart",
///     Description = "Adds a product to the shopping cart.",
///     ReadOnly = false)]
/// public async Task&lt;string&gt; AddToCart(
///     [WebMcpParam("Product SKU", Required = true)] string sku,
///     [WebMcpParam("Quantity")] int qty = 1)
/// {
///     await CartService.AddAsync(sku, qty);
///     return $"Added {qty}Ã— {sku} to cart.";
/// }
/// </code>
/// </example>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class WebMcpToolAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WebMcpToolAttribute"/> class.
    /// </summary>
    /// <param name="name">The tool name in snake_case format (e.g., "add_to_cart"). Must be unique per page.</param>
    public WebMcpToolAttribute(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        Name = name;
    }

    /// <summary>
    /// Gets the tool name in snake_case format.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets or sets the natural-language description of what the tool does.
    /// This description is used by AI agents to determine when to invoke the tool.
    /// Required and must not be empty.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether this tool is read-only.
    /// Read-only tools (like search or list operations) may not require user confirmation before execution.
    /// Default is false.
    /// </summary>
    public bool ReadOnly { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether this tool returns user-generated or untrusted content.
    /// Set to true for tools that return data from external sources or user input.
    /// Default is false.
    /// </summary>
    public bool UntrustedContent { get; set; } = false;

    /// <summary>
    /// Gets or sets a comma-separated list of HTTPS origins that may access this tool cross-origin.
    /// Example: "https://partner.example.com,https://dashboard.example.com".
    /// All origins must use HTTPS.
    /// </summary>
    public string? ExposedTo { get; set; }
}
