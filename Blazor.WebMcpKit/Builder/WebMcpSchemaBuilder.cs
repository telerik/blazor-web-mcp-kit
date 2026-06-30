using System.Reflection;
using System.Text.Json;
using Blazor.WebMcpKit.Infrastructure;

namespace Blazor.WebMcpKit.Builder;

/// <summary>
/// Converts a <see cref="MethodInfo"/> annotated with
/// <see cref="WebMcpToolAttribute"/> and <see cref="WebMcpParamAttribute"/>
/// into a <see cref="WebMcpToolDefinition"/> suitable for JS interop.
/// </summary>
internal static class WebMcpSchemaBuilder
{
    private static readonly Dictionary<Type, string> TypeMap = new()
    {
        { typeof(string), "string" },
        { typeof(bool), "boolean" },
        { typeof(int), "integer" },
        { typeof(long), "integer" },
        { typeof(float), "number" },
        { typeof(double), "number" },
        { typeof(decimal), "number" },
        { typeof(Guid), "string" },
        { typeof(DateTime), "string" },
    };

    public static WebMcpToolDefinition Build(MethodInfo method, WebMcpToolAttribute toolAttr, Func<JsonElement, Task<string>> execute)
    {
        var inputSchema = BuildInputSchema(method);
        var exposedTo = ParseExposedTo(toolAttr.ExposedTo);

        return new WebMcpToolDefinition
        {
            Name = toolAttr.Name,
            Description = toolAttr.Description,
            InputSchema = inputSchema,
            Annotations = new WebMcpToolAnnotations(toolAttr.ReadOnly, toolAttr.UntrustedContent),
            ExposedTo = exposedTo,
            Execute = execute
        };
    }

    private static WebMcpInputSchema BuildInputSchema(MethodInfo method)
    {
        var properties = new Dictionary<string, WebMcpSchemaProperty>();
        var required = new List<string>();

        foreach (var param in method.GetParameters())
        {
            if (ShouldSkipParameter(param))
            {
                continue;
            }

            var jsonName = param.Name ?? param.Position.ToString();
            var paramAttr = param.GetCustomAttribute<WebMcpParamAttribute>();

            properties[jsonName] = BuildProperty(param.ParameterType, paramAttr);

            if (IsRequiredParameter(param, paramAttr))
            {
                required.Add(jsonName);
            }
        }

        return new WebMcpInputSchema
        {
            Type = "object",
            Properties = properties.Count > 0 ? properties : null,
            Required = required.Count > 0 ? required : null
        };
    }

    private static bool ShouldSkipParameter(ParameterInfo param)
    {
        return param.IsExcluded();
    }

    private static bool IsRequiredParameter(ParameterInfo param, WebMcpParamAttribute? attr)
    {
        return attr?.Required == true || !IsNullable(param);
    }

    private static WebMcpSchemaProperty BuildProperty(Type type, WebMcpParamAttribute? attr)
    {
        if (attr?.Enum is { Length: > 0 })
        {
            return BuildAttributeEnumProperty(type, attr);
        }

        var baseType = Nullable.GetUnderlyingType(type) ?? type;

        if (baseType.IsEnum)
        {
            return BuildTypeEnumProperty(baseType, attr);
        }

        return BuildSimpleProperty(type, attr?.Description);
    }

    private static WebMcpSchemaProperty BuildAttributeEnumProperty(Type type, WebMcpParamAttribute attr)
    {
        var baseType = Nullable.GetUnderlyingType(type) ?? type;
        var jsonType = TypeMap.GetValueOrDefault(baseType, "string");

        var oneOf = BuildOneOfOptions(attr.Enum!, attr.EnumTitles);

        return new WebMcpSchemaProperty
        {
            Type = jsonType,
            Description = attr.Description,
            Enum = attr.Enum,
            OneOf = oneOf
        };
    }

    private static WebMcpSchemaProperty BuildTypeEnumProperty(Type enumType, WebMcpParamAttribute? attr)
    {
        var enumNames = Enum.GetNames(enumType);

        return new WebMcpSchemaProperty
        {
            Type = "string",
            Description = attr?.Description,
            Enum = enumNames
        };
    }

    private static WebMcpSchemaProperty BuildSimpleProperty(Type type, string? description)
    {
        var baseType = Nullable.GetUnderlyingType(type) ?? type;
        var jsonType = TypeMap.GetValueOrDefault(baseType, "string");

        return new WebMcpSchemaProperty
        {
            Type = jsonType,
            Description = description
        };
    }

    private static IReadOnlyList<WebMcpSchemaConstOption>? BuildOneOfOptions(string[] enumValues, string[]? titles)
    {
        if (titles is null || titles.Length != enumValues.Length)
        {
            return null;
        }

        return enumValues
            .Zip(titles, (value, title) => new WebMcpSchemaConstOption
            {
                Type = "string",
                Const = value,
                Title = title
            })
            .ToList();
    }

    private static bool IsNullable(ParameterInfo param)
    {
        if (param.ParameterType.IsValueType)
        {
            return Nullable.GetUnderlyingType(param.ParameterType) is not null;
        }

        var nullabilityCtx = new NullabilityInfoContext();
        return nullabilityCtx.Create(param).WriteState == NullabilityState.Nullable;
    }

    private static IReadOnlyList<string>? ParseExposedTo(string? exposedTo)
    {
        if (string.IsNullOrWhiteSpace(exposedTo))
        {
            return null;
        }

        return exposedTo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
