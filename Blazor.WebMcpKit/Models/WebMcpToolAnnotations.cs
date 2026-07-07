namespace Blazor.WebMcpKit;

/// <summary>
/// Provides behavioral hints about a WebMCP tool to the AI agent.
/// These map directly to the MCP tool annotations specification.
/// </summary>
/// <param name="ReadOnlyHint">
/// When <see langword="true"/>, indicates the tool only reads data and produces no side-effects
/// (e.g., list or search operations). AI agents may skip confirmation prompts for read-only tools.
/// Defaults to <see langword="false"/>.
/// </param>
/// <param name="UntrustedContentHint">
/// When <see langword="true"/>, indicates the tool may return user-generated or externally sourced
/// content that should be treated as untrusted by the AI agent.
/// Defaults to <see langword="false"/>.
/// </param>
public sealed record WebMcpToolAnnotations(bool ReadOnlyHint = false, bool UntrustedContentHint = false);
