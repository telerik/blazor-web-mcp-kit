using System.Text.Json;

namespace Blazor.WebMcpKit;

public sealed class WebMcpToolDefinition
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required WebMcpInputSchema InputSchema { get; init; }
    public WebMcpToolAnnotations Annotations { get; init; } = new();
    public IReadOnlyList<string>? ExposedTo { get; init; }
    public required Func<JsonElement, Task<string>> Execute { get; init; }
}
