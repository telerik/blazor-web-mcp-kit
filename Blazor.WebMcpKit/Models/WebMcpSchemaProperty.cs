using System.Text.Json.Serialization;

namespace Blazor.WebMcpKit;

/// <summary>
/// Represents a single parameter's JSON Schema definition within a <see cref="WebMcpInputSchema"/>.
/// Controls how the AI agent understands and validates the value it must supply.
/// </summary>
public sealed class WebMcpSchemaProperty
{
    /// <summary>
    /// Gets the JSON Schema primitive type of the parameter
    /// (e.g., <c>"string"</c>, <c>"integer"</c>, <c>"number"</c>, <c>"boolean"</c>).
    /// <see langword="null"/> when the type is expressed via <see cref="OneOf"/>.
    /// </summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }

    /// <summary>
    /// Gets the natural-language description of the parameter's purpose and expected format.
    /// Used by the AI agent to understand what value to supply.
    /// </summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>
    /// Gets the list of allowed string values for this parameter (JSON Schema <c>enum</c> constraint).
    /// When set, the AI agent must supply one of these exact values.
    /// </summary>
    [JsonPropertyName("enum")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Enum { get; init; }

    /// <summary>
    /// Gets the list of <c>oneOf</c> sub-schemas, each pairing a <c>const</c> value with a
    /// human-readable <c>title</c>. Used when <see cref="WebMcpParamAttribute.EnumTitles"/>
    /// are provided alongside <see cref="WebMcpParamAttribute.Enum"/>.
    /// </summary>
    [JsonPropertyName("oneOf")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<WebMcpSchemaConstOption>? OneOf { get; init; }
}
