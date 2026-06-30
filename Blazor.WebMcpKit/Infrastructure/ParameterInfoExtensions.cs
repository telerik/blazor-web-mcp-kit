using System.Reflection;

namespace Blazor.WebMcpKit.Infrastructure;

internal static class ParameterInfoExtensions
{
    public static bool IsExcluded(this ParameterInfo param)
    {
        return param.GetCustomAttribute<WebMcpIgnoreAttribute>() is not null
            || param.ParameterType == typeof(CancellationToken);
    }
}
