using System.Text.Json.Serialization;

namespace Blazor.WebMcpKit;

/// <summary>
/// Represents a single entry in a JSON Schema <c>oneOf</c> list, pairing a constant value
/// with a human-readable title. Used to build annotated enum constraints in
/// <see cref="WebMcpSchemaProperty.OneOf"/>.
/// </summary>
public sealed class WebMcpSchemaConstOption
{
    /// <summary>
    /// Gets the JSON Schema primitive type of the constant value. Defaults to <c>"string"</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "string";

    /// <summary>
    /// Gets the exact constant value the AI agent must supply when selecting this option.
    /// Maps to the JSON Schema <c>const</c> keyword.
    /// </summary>
    [JsonPropertyName("const")]
    public string Const { get; init; } = string.Empty;

    /// <summary>
    /// Gets the human-readable label for this option, displayed as a friendly name
    /// for the <see cref="Const"/> value. Maps to the JSON Schema <c>title</c> keyword.
    /// </summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }
}
