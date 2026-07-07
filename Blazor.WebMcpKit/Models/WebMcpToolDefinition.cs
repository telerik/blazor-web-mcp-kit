using System.Text.Json;

namespace Blazor.WebMcpKit;

/// <summary>
/// Describes a WebMCP tool that can be registered with the browser's WebMCP API
/// and invoked by AI agents.
/// </summary>
/// <remarks>
/// Use <see cref="WebMcpToolAttribute"/> on component methods for automatic registration,
/// or construct this type manually and call
/// <see cref="IWebMcpRegistry.RegisterToolAsync"/> for programmatic control.
/// </remarks>
public sealed class WebMcpToolDefinition
{
    /// <summary>
    /// Gets the unique tool name in snake_case format (e.g., <c>add_to_cart</c>).
    /// Must be unique within a page. Used as the identifier by the AI agent.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the natural-language description of what the tool does.
    /// This is the primary signal the AI agent uses to decide when to invoke the tool.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the JSON Schema describing the tool's input parameters.
    /// </summary>
    public required WebMcpInputSchema InputSchema { get; init; }

    /// <summary>
    /// Gets the MCP annotations that provide behavioral hints to the AI agent,
    /// such as whether the tool is read-only or returns untrusted content.
    /// Defaults to <c>ReadOnlyHint: false, UntrustedContentHint: false</c>.
    /// </summary>
    public WebMcpToolAnnotations Annotations { get; init; } = new();

    /// <summary>
    /// Gets the list of HTTPS origins allowed to access this tool cross-origin.
    /// All entries must be absolute HTTPS origins (e.g., <c>https://partner.example.com</c>).
    /// When <see langword="null"/> or empty, only the current origin may invoke the tool.
    /// </summary>
    public IReadOnlyList<string>? ExposedTo { get; init; }

    /// <summary>
    /// Gets the delegate that executes the tool logic.
    /// Receives the parsed JSON arguments and returns a plain-text or JSON string result.
    /// </summary>
    public required Func<JsonElement, Task<string>> Execute { get; init; }
}
