# Blazor.WebMcpKit

> **JS-free C# API to expose Blazor methods as [WebMCP](https://developer.chrome.com/docs/ai/webmcp) tools for AI agents in Chrome.**

[![NuGet](https://img.shields.io/nuget/v/Blazor.WebMcpKit)](https://www.nuget.org/packages/Blazor.WebMcpKit)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

WebMCP is a Chrome API (`document.modelContext`) that lets websites expose structured tools to AI agents running in the browser. This package wraps the [Imperative API](https://developer.chrome.com/docs/ai/webmcp/imperative-api) so .NET developers can register tools from C# without writing JavaScript.

---

## Requirements

| Requirement | Details |
|---|---|
| Chrome | ≥ 150 with [WebMCP origin trial](https://developer.chrome.com/origintrials/#/register_trial/4163014905550602241) or `chrome://flags/#web-model-context-protocol` |
| .NET | 9.0+ |
| Blazor | Server or WebAssembly |

---

## Quick Start

### 1. Install

```bash
dotnet add package Blazor.WebMcpKit
```

### 2. Register services

```csharp
// Program.cs
builder.Services.AddWebMcp();
```

### 3. Expose tools via attributes

Inherit `WebMcpComponentBase` for automatic tool lifecycle management:

```razor
@page "/shop"
@inherits Blazor.WebMcpKit.Annotations.WebMcpComponentBase
@using Blazor.WebMcpKit.Attributes

@code {
    [WebMcpTool("add_to_cart",
        Description = "Adds a product to the shopping cart by SKU. Returns confirmation.",
        ReadOnly = false)]
    public async Task<string> AddToCart(
        [WebMcpParam("Product SKU", Required = true)] string sku,
        [WebMcpParam("Quantity (default 1)")] int qty = 1)
    {
        await CartService.AddAsync(sku, qty);
        return $"Added {qty}× {sku} to cart.";
    }

    [WebMcpTool("get_cart",
        Description = "Returns the current cart contents as JSON.",
        ReadOnly = true)]
    public async Task<string> GetCart()
    {
        var items = await CartService.GetItemsAsync();
        return System.Text.Json.JsonSerializer.Serialize(items);
    }
}
```

---

## Attribute Reference

### `[WebMcpTool]`

| Property | Type | Description |
|---|---|---|
| `name` (ctor) | `string` | Tool name in snake_case (must be unique per page) |
| `Description` | `string` | Natural-language description for AI agents (**required**) |
| `ReadOnly` | `bool` | Maps to `annotations.readOnlyHint` |
| `UntrustedContent` | `bool` | Maps to `annotations.untrustedContentHint` (set `true` for user-generated content) |
| `ExposedTo` | `string` | Comma-separated list of `https://` origins allowed cross-origin access |

### `[WebMcpParam]`

| Property | Type | Description |
|---|---|---|
| `description` (ctor) | `string` | Parameter description in JSON Schema |
| `Required` | `bool` | Adds property to `inputSchema.required[]` |
| `Enum` | `string[]` | Allowed string values (builds `enum` constraint) |
| `EnumTitles` | `string[]` | Human-readable titles per enum value (builds `oneOf` sub-schemas with `const`+`title` pairs, must match `Enum` length) |

### `[WebMcpIgnore]`

Excludes a parameter from the JSON Schema. Applied automatically to `CancellationToken` parameters:

```csharp
public async Task<string> Search(
    string query,
    [WebMcpIgnore] ISearchService search)
```

---

## Programmatic Registration

For tools that are registered or unregistered dynamically at runtime, inject `IWebMcpRegistry` and build a `WebMcpToolDefinition` directly:

```razor
@inject IWebMcpRegistry WebMcpRegistry
@using Blazor.WebMcpKit.Models

@code {
    private const string ToolName = "clear_completed";
    private bool _registered;

    private WebMcpToolDefinition BuildDefinition() => new()
    {
        Name = ToolName,
        Description = "Removes all completed items from the list.",
        Annotations = new WebMcpToolAnnotations(ReadOnlyHint: false),
        InputSchema = new WebMcpInputSchema { Type = "object" },
        Execute = async _ =>
        {
            // tool logic here
            await Task.CompletedTask;
            return "Done.";
        }
    };

    private async Task RegisterAsync()
    {
        await WebMcpRegistry.RegisterToolAsync(BuildDefinition());
        _registered = true;
    }

    private async Task UnregisterAsync()
    {
        await WebMcpRegistry.UnregisterToolAsync(ToolName);
        _registered = false;
    }
}
```

For tools with typed input parameters, populate `InputSchema` using `WebMcpInputSchema` and `WebMcpSchemaProperty`:

```csharp
InputSchema = new WebMcpInputSchema
{
    Properties = new Dictionary<string, WebMcpSchemaProperty>
    {
        ["timeframe"] = new WebMcpSchemaProperty
        {
            Type = "string",
            Description = "Timeframe for the search",
            Enum = ["today", "last_7_days", "last_30_days"]
        }
    },
    Required = ["timeframe"]
}
```

---

## Cross-Origin Exposure

Expose a tool to specific trusted origins:

```csharp
[WebMcpTool("get_profile",
    Description = "Returns the public user profile.",
    ReadOnly = true,
    ExposedTo = "https://partner.example.com,https://dashboard.example.com")]
public Task<string> GetProfile() { ... }
```

Or when registering programmatically:

```csharp
new WebMcpToolDefinition
{
    Name = "get_profile",
    Description = "Returns the public user profile.",
    ExposedTo = ["https://partner.example.com"],
    // ...
}
```

---

## License