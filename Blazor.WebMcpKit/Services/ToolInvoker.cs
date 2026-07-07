using System.Reflection;
using System.Text.Json;
using Blazor.WebMcpKit.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Blazor.WebMcpKit.Services;

internal static class ToolInvoker
{
    public static Func<JsonElement, Task<string>> CreateToolExecutor(MethodInfo method, object instance, string toolName, ILogger? logger = null)
    {
        return async (JsonElement args) =>
        {
            var parameters = MapParametersFromJson(method, args);
            return await InvokeToolMethodAsync(method, instance, parameters, toolName, logger);
        };
    }

    private static object?[] MapParametersFromJson(MethodInfo method, JsonElement args)
    {
        var paramInfos = method.GetParameters();
        var mappedArgs = new object?[paramInfos.Length];

        for (var idx = 0; idx < paramInfos.Length; idx++)
        {
            var param = paramInfos[idx];
            mappedArgs[idx] = GetParameterValue(param, args);
        }

        return mappedArgs;
    }

    private static object? GetParameterValue(ParameterInfo param, JsonElement args)
    {
        if (ShouldIgnoreParameter(param))
        {
            return param.ParameterType == typeof(CancellationToken)
                ? CancellationToken.None
                : null;
        }

        var paramName = param.Name ?? "";

        if (args.TryGetProperty(paramName, out var element))
        {
            var underlying = Nullable.GetUnderlyingType(param.ParameterType) ?? param.ParameterType;
            return JsonSerializer.Deserialize(element, underlying, WebMcpJsonOptions.Default);
        }

        if (param.HasDefaultValue)
        {
            return param.DefaultValue;
        }

        return null;
    }

    private static bool ShouldIgnoreParameter(ParameterInfo param) => param.IsExcluded();

    private static async Task<string> InvokeToolMethodAsync(MethodInfo method, object instance, object?[] parameters, string toolName, ILogger? logger)
    {
        try
        {
            var result = method.Invoke(instance, parameters);
            return await ConvertResultAsync(result);
        }
        catch (TargetInvocationException tie) when (tie.InnerException is not null)
        {
            logger?.LogError(tie.InnerException, "WebMCP tool '{ToolName}' threw an exception.", toolName);
            return $"Tool '{toolName}' failed.";
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "WebMCP tool '{ToolName}' threw an unexpected exception.", toolName);
            return $"Tool '{toolName}' failed.";
        }
    }

    private static async Task<string> ConvertResultAsync(object? result)
    {
        return result switch
        {
            null => string.Empty,
            string str => str,
            Task<string> typedTask => await typedTask,
            Task task => await ConvertTaskAsync(task),
            _ when TryGetValueTask(result, out var task) => await ConvertTaskAsync(task!),
            _ => Serialize(result)
        };
    }

    private static async Task<string> ConvertTaskAsync(Task task)
    {
        await task;
        var resultProp = task.GetType().GetProperty("Result");
        return resultProp is null ? string.Empty : Serialize(resultProp.GetValue(task));
    }

    private static bool TryGetValueTask(object obj, out Task? task)
    {
        var type = obj.GetType();
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ValueTask<>))
        {
            task = type.GetMethod("AsTask")!.Invoke(obj, null) as Task;
            return true;
        }

        if (type == typeof(ValueTask))
        {
            task = ((ValueTask)obj).AsTask();
            return true;
        }

        task = null;
        return false;
    }

    private static string Serialize(object? value)
    {
        if (value is null) return string.Empty;
        try
        {
            return JsonSerializer.Serialize(value, WebMcpJsonOptions.Default);
        }
        catch
        {
            return value.ToString() ?? string.Empty;
        }
    }
}
