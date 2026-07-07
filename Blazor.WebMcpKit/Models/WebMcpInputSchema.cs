using System.Text.Json.Serialization;

namespace Blazor.WebMcpKit;

/// <summary>
/// Represents the JSON Schema object that describes the input parameters accepted by a WebMCP tool.
/// Serialized and sent to the browser's WebMCP API during tool registration.
/// </summary>
public sealed class WebMcpInputSchema
{
    /// <summary>
    /// Gets the JSON Schema type. Always <c>"object"</c> for WebMCP tool inputs.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "object";

    /// <summary>
    /// Gets the map of parameter names to their JSON Schema property definitions.
    /// <see langword="null"/> when the tool accepts no parameters.
    /// </summary>
    [JsonPropertyName("properties")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, WebMcpSchemaProperty>? Properties { get; init; }

    /// <summary>
    /// Gets the list of parameter names the AI agent must supply when invoking the tool.
    /// <see langword="null"/> when no parameters are required.
    /// </summary>
    [JsonPropertyName("required")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Required { get; init; }
}
