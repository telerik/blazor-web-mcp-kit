using Blazor.WebMcpKit.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Blazor.WebMcpKit.Extensions;

/// <summary>
/// Extension methods for registering WebMCP services.
/// </summary>
public static class WebMcpServiceCollectionExtensions
{
    /// <summary>
    /// Registers WebMCP services for tool registration and management.
    /// Call this in Program.cs before building the application.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    /// <example>
    /// <code>
    /// var builder = WebApplication.CreateBuilder(args);
    /// builder.Services.AddWebMcp();
    /// </code>
    /// </example>
    public static IServiceCollection AddWebMcp(this IServiceCollection services)
    {
        services.AddScoped<IWebMcpRegistry, WebMcpRegistry>();
        return services;
    }
}
