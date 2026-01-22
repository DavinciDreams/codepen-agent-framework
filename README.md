# CodePen Agent Framework

A comprehensive C# integration toolkit for CodePen, designed for AI/LLM systems and agent orchestration frameworks.

## Overview

This is a CodePen integration toolkit for AI/LLM systems (NOT Microsoft Agent Framework). It provides a complete set of tools for:

- Creating CodePen pens using the prefill API
- Generating embed HTML for Pens
- Accessing OEmbed data for automatic embedding
- Using URL extensions to access raw code, screenshots, and custom editor layouts

## Features

- **Complete API Coverage**: Full implementation of CodePen's prefill, embed, OEmbed, and URL extension APIs
- **Async/Await Support**: All methods support async/await patterns with cancellation tokens
- **Error Handling**: Comprehensive try-catch blocks with descriptive error messages
- **XML Documentation**: Full XML documentation for all public classes and methods
- **Framework Integration**: Ready for Microsoft Semantic Kernel and other orchestration frameworks
- **Extended Input Models**: Includes all properties from TypeScript implementations (preprocessors, external resources, tags, etc.)

## Installation

```bash
dotnet add package CodePenAgentFramework
```

Or reference the project directly:

```xml
<ProjectReference Include="path/to/CodePenAgentFramework.csproj" />
```

## Quick Start

### Basic Usage

```csharp
using CodePenAgentFramework;

// Create an agent instance
using var agent = new CodePenAgent();

// Create a CodePen pen
var createInput = new CreatePenInput
{
    Html = "<div>Hello, World!</div>",
    Css = "div { color: blue; }",
    Js = "console.log('Hello!');",
    Editors = "111",
    Title = "My First Pen",
    Description = "A simple example pen"
};

var result = await agent.CreatePenAsync(createInput);

if (result.Success)
{
    Console.WriteLine($"Prefill URL: {result.Url}");
}
```

### Generate Embed Code

```csharp
var embedInput = new EmbedPenInput
{
    PenId = "abc123",
    Username = "username",
    Height = 400,
    ThemeId = "dark",
    DefaultTab = "result",
    Editable = false
};

var embedResult = agent.EmbedPen(embedInput);

if (embedResult.Success && embedResult.Data is Dictionary<string, object> data)
{
    string embedHtml = data["embedHtml"]?.ToString() ?? "";
    Console.WriteLine(embedHtml);
}
```

### Access OEmbed Data

```csharp
var oembedInput = new OEmbedPenInput
{
    PenUrl = "https://codepen.io/username/pen/abc123",
    Format = "json",
    Fetch = true
};

var oembedResult = await agent.OEmbedPenAsync(oembedInput);

if (oembedResult.Success)
{
    Console.WriteLine($"OEmbed Data: {JsonSerializer.Serialize(oembedResult.Data)}");
}
```

### Use URL Extensions

```csharp
// Access raw code
var codeInput = new UrlExtensionsInput
{
    PenUrl = "https://codepen.io/username/pen/abc123",
    ExtensionType = "code",
    CodeType = "html"
};

var codeResult = await agent.UrlExtensionsAsync(codeInput);

// Get screenshot
var screenshotInput = new UrlExtensionsInput
{
    PenUrl = "https://codepen.io/username/pen/abc123",
    ExtensionType = "screenshot",
    ScreenshotSize = "large"
};

var screenshotResult = await agent.UrlExtensionsAsync(screenshotInput);

// Custom editor layout
var editorInput = new UrlExtensionsInput
{
    PenUrl = "https://codepen.io/username/pen/abc123",
    ExtensionType = "editor",
    Layout = "left",
    Editors = "1010"
};

var editorResult = await agent.UrlExtensionsAsync(editorInput);
```

## Workflows

The `CodePenWorkflow` class provides high-level orchestrations:

```csharp
using var workflow = new CodePenWorkflow();

// Create and embed in one operation
var (prefillUrl, embedCode) = await workflow.CreateAndEmbedComponentAsync(
    createInput,
    embedInput
);

// Analyze and modify existing pen
var newPenUrl = await workflow.AnalyzeAndModifyPenAsync(
    codeInput,
    newPenInput
);

// Generate multiple embed variations
var variations = new List<EmbedVariation>
{
    new() { Name = "small", Height = 300 },
    new() { Name = "large", Height = 600, ThemeId = "dark" }
};

var embeds = await workflow.GenerateEmbedVariationsAsync(
    penUrl,
    variations
);
```

## Framework Integration

### Microsoft Semantic Kernel

```csharp
using CodePenAgentFramework;

// Register CodePen functions
var agent = CodePenSkillRegistration.CreateAgent();

// Get function metadata
var functions = CodePenSkillRegistration.GetFunctionMetadata();

// Get OpenAI function definitions
var openaiFunctions = CodePenSkillRegistration.GetOpenAIFunctionDefinitions();
```

### Custom Registration

```csharp
// Register with your own framework
CodePenSkillRegistration.RegisterSkill(myRegistry, agent);
```

## Input Models

### CreatePenInput

| Property | Type | Description |
|----------|-------|-------------|
| Html | string | HTML content for the CodePen |
| Css | string | CSS content for the CodePen |
| Js | string | JavaScript content for the CodePen |
| Editors | string | Which editors to show (e.g., "101", "111") |
| Title | string? | Optional title |
| Description | string? | Optional description |
| CssPreProcessor | string? | CSS preprocessor (scss, sass, less, etc.) |
| HtmlPreProcessor | string? | HTML preprocessor (slim, haml, pug, etc.) |
| JsPreProcessor | string? | JS preprocessor (coffeescript, typescript, babel, etc.) |
| CssExternal | string? | External CSS resources (comma-separated URLs) |
| JsExternal | string? | External JS resources (comma-separated URLs) |
| Tags | string? | Tags for the pen (comma-separated) |

### EmbedPenInput

| Property | Type | Description |
|----------|-------|-------------|
| PenId | string | The Pen ID or slug |
| Username | string? | The username of the Pen author |
| Height | int | Height of the embed in pixels (default: 300) |
| ThemeId | string? | Theme ID or keyword ("light", "dark") |
| DefaultTab | string | Default tab to show (default: "result") |
| Editable | bool | Whether the embed is editable (default: false) |
| Preview | bool | Whether to use click-to-play preview mode (default: false) |
| ClickToLoad | bool | Whether to use click-to-load mode (default: false) |
| Title | string? | Optional title for the embed |
| Description | string? | Optional description for the embed |

### OEmbedPenInput

| Property | Type | Description |
|----------|-------|-------------|
| PenUrl | string | The full CodePen Pen URL |
| Format | string | Response format: "json" or "js" (default: "json") |
| Callback | string? | Callback function name for JSONP format |
| Height | int? | Custom height for the embed iframe in pixels |
| Fetch | bool | Whether to fetch the actual OEmbed data (default: false) |

### UrlExtensionsInput

| Property | Type | Description |
|----------|-------|-------------|
| PenUrl | string | The full CodePen Pen URL |
| ExtensionType | string | Type: "code", "screenshot", or "editor" |
| CodeType | string? | Code type for code access (required when extensionType="code") |
| ScreenshotSize | string? | Screenshot size: "large" or "small" (required when extensionType="screenshot") |
| Layout | string? | Editor layout: "left", "right", or "top" (for extensionType="editor") |
| Editors | string? | Which editors to show as a 4-digit string (for extensionType="editor") |

## Error Handling

All methods return a `CodePenResult` object:

```csharp
public class CodePenResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public string Message { get; set; }
    public string? Url { get; set; }
    public object? Data { get; set; }
}
```

Always check `Success` before using other properties:

```csharp
var result = await agent.CreatePenAsync(input);

if (!result.Success)
{
    Console.WriteLine($"Error: {result.Error}");
    Console.WriteLine($"Message: {result.Message}");
    // Handle error
}
else
{
    // Use result.Url and result.Data
}
```

## Advanced Usage

### Custom HttpClient

```csharp
var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(60)
};

using var agent = new CodePenAgent(httpClient);
```

### Cancellation Tokens

```csharp
var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromSeconds(5));

try
{
    var result = await agent.CreatePenAsync(input, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation was cancelled");
}
```

### Extract Pen Information

```csharp
// Extract pen info from URL
var (username, penId) = agent.ExtractPenInfo("https://codepen.io/user/pen/abc123");

Console.WriteLine($"Username: {username}");
Console.WriteLine($"Pen ID: {penId}");
```

## API Reference

See the XML documentation in the source code for complete API reference.

## Contributing

Contributions are welcome! Please ensure:

1. All public methods have XML documentation
2. Error handling follows the established patterns
3. Async methods support cancellation tokens
4. Unit tests are included for new features

## License

MIT License - see LICENSE file for details

## Acknowledgments

Based on the TypeScript CodePen tools implementation from [codepen-tools](https://github.com/tpmjs/codepen-tools).
