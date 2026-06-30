namespace Blazor.WebMcpKit;

/// <summary>
/// Adds metadata to a WebMCP tool parameter for JSON Schema generation.
/// Use this attribute to specify parameter descriptions, requirements, and validation constraints.
/// </summary>
/// <example>
/// <code>
/// [WebMcpTool("search_orders", Description = "Searches order history.")]
/// public async Task&lt;string&gt; SearchOrders(
///     [WebMcpParam("Search query", Required = true)] string query,
///     [WebMcpParam("Time period",
///         Enum = new[] { "today", "week", "month" },
///         EnumTitles = new[] { "Today", "Last 7 Days", "Last 30 Days" })]
///     string period = "today")
/// {
///     // Implementation
/// }
/// </code>
/// </example>
[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class WebMcpParamAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WebMcpParamAttribute"/> class.
    /// </summary>
    /// <param name="description">A natural-language description of the parameter's purpose and expected format.</param>
    public WebMcpParamAttribute(string description)
    {
        Description = description;
    }

    /// <summary>
    /// Gets the parameter description that will appear in the JSON Schema.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets or sets a value indicating whether this parameter is required.
    /// Required parameters must be provided by the AI agent when invoking the tool.
    /// Default is false.
    /// </summary>
    public bool Required { get; set; } = false;

    /// <summary>
    /// Gets or sets the allowed string values for this parameter (JSON Schema enum constraint).
    /// When set, the AI agent can only provide one of these values.
    /// </summary>
    public string[]? Enum { get; set; }

    /// <summary>
    /// Gets or sets human-readable titles for each enum value.
    /// Must have the same length as <see cref="Enum"/>.
    /// Used to generate JSON Schema oneOf sub-schemas with const+title pairs.
    /// </summary>
    public string[]? EnumTitles { get; set; }
}
