using System.Text.Json.Serialization;

namespace Blazor.WebMcpKit;

public sealed class WebMcpSchemaConstOption
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "string";

    [JsonPropertyName("const")]
    public string Const { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }
}
