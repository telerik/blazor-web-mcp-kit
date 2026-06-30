namespace Blazor.WebMcpKit;

/// <summary>
/// Service for registering and managing WebMCP tools.
/// </summary>
public interface IWebMcpRegistry
{
    /// <summary>
    /// Registers a tool so it can be invoked by AI agents.
    /// </summary>
    Task RegisterToolAsync(WebMcpToolDefinition definition, CancellationToken ct = default);

    /// <summary>
    /// Unregisters a previously registered tool by name.
    /// </summary>
    Task UnregisterToolAsync(string toolName);
}
