using System;
using System.Collections.Generic;
using System.Reflection;

namespace CodePenAgentFramework
{
    /// <summary>
    /// Provides registration methods for integrating CodePenAgent with orchestration frameworks.
    /// Supports Microsoft Semantic Kernel and other AI/LLM agent frameworks.
    /// </summary>
    public static class CodePenSkillRegistration
    {
        /// <summary>
        /// Registers CodePenAgent functions with a generic skill registry.
        /// This method can be adapted to work with various orchestration frameworks.
        /// </summary>
        /// <param name="registry">The skill registry instance.</param>
        /// <param name="agent">Optional CodePenAgent instance. If null, a new instance will be created.</param>
        public static void RegisterSkill(object registry, CodePenAgent? agent = null)
        {
            if (registry == null)
            {
                throw new ArgumentNullException(nameof(registry));
            }

            var codePenAgent = agent ?? new CodePenAgent();

            // Use reflection to register functions dynamically
            RegisterFunction(registry, "CreatePen", codePenAgent, typeof(CodePenAgent).GetMethod(nameof(CodePenAgent.CreatePenAsync))!);
            RegisterFunction(registry, "EmbedPen", codePenAgent, typeof(CodePenAgent).GetMethod(nameof(CodePenAgent.EmbedPen))!);
            RegisterFunction(registry, "OEmbedPen", codePenAgent, typeof(CodePenAgent).GetMethod(nameof(CodePenAgent.OEmbedPenAsync))!);
            RegisterFunction(registry, "UrlExtensions", codePenAgent, typeof(CodePenAgent).GetMethod(nameof(CodePenAgent.UrlExtensionsAsync))!);
        }

        /// <summary>
        /// Registers a single function with registry using reflection.
        /// </summary>
        /// <param name="registry">The skill registry instance.</param>
        /// <param name="functionName">The name of function to register.</param>
        /// <param name="target">The target object containing the method.</param>
        /// <param name="methodInfo">The method information.</param>
        private static void RegisterFunction(object registry, string functionName, object target, MethodInfo methodInfo)
        {
            try
            {
                // Try to find RegisterFunction method on registry
                var registerMethod = registry.GetType().GetMethod(
                    "RegisterFunction",
                    new[] { typeof(string), typeof(Delegate) });

                if (registerMethod != null)
                {
                    // Create a delegate for method
                    var delegateType = typeof(Func<,>).MakeGenericType(methodInfo.GetParameters()[0].ParameterType, methodInfo.ReturnType);
                    var funcDelegate = Delegate.CreateDelegate(delegateType, target, methodInfo);

                    registerMethod.Invoke(registry, new object[] { functionName, funcDelegate });
                }
                else
                {
                    // Try alternative registration patterns
                    var addMethod = registry.GetType().GetMethod(
                        "AddFunction",
                        new[] { typeof(string), typeof(Delegate) });

                    if (addMethod != null)
                    {
                        var delegateType = typeof(Func<,>).MakeGenericType(methodInfo.GetParameters()[0].ParameterType, methodInfo.ReturnType);
                        var funcDelegate = Delegate.CreateDelegate(delegateType, target, methodInfo);

                        addMethod.Invoke(registry, new object[] { functionName, funcDelegate });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to register function '{functionName}' with provided registry. " +
                    $"Ensure registry supports dynamic function registration. Details: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets a dictionary of function metadata for CodePenAgent functions.
        /// This can be used by frameworks that require explicit function descriptions.
        /// </summary>
        /// <returns>A dictionary mapping function names to their metadata.</returns>
        public static Dictionary<string, FunctionMetadata> GetFunctionMetadata()
        {
            return new Dictionary<string, FunctionMetadata>
            {
                {
                    "CreatePen",
                    new FunctionMetadata
                    {
                        Name = "CreatePen",
                        Description = "Create a CodePen pen using CodePen prefill API. Generates a URL that can be used to fork or view the pen.",
                        InputType = typeof(CreatePenInput),
                        OutputType = typeof(CodePenResult),
                        IsAsync = true
                    }
                },
                {
                    "EmbedPen",
                    new FunctionMetadata
                    {
                        Name = "EmbedPen",
                        Description = "Generate CodePen embed HTML code for embedding Pens in websites. Supports customization of theme, height, default tabs, editable mode, and preview mode.",
                        InputType = typeof(EmbedPenInput),
                        OutputType = typeof(CodePenResult),
                        IsAsync = false
                    }
                },
                {
                    "OEmbedPen",
                    new FunctionMetadata
                    {
                        Name = "OEmbedPen",
                        Description = "Generate CodePen OEmbed API URLs and optionally fetch OEmbed data. OEmbed allows automatic embedding of CodePen Pens in platforms like WordPress, Medium, and Notion.",
                        InputType = typeof(OEmbedPenInput),
                        OutputType = typeof(CodePenResult),
                        IsAsync = true
                    }
                },
                {
                    "UrlExtensions",
                    new FunctionMetadata
                    {
                        Name = "UrlExtensions",
                        Description = "Generate CodePen URL extensions for accessing raw code, preprocessed code, screenshots, and custom editor layouts. Useful for linking code between Pens or getting Pen assets.",
                        InputType = typeof(UrlExtensionsInput),
                        OutputType = typeof(CodePenResult),
                        IsAsync = true
                    }
                }
            };
        }

        /// <summary>
        /// Gets function definitions in OpenAI function calling format.
        /// This can be used when integrating with OpenAI-compatible APIs.
        /// </summary>
        /// <returns>A list of function definitions.</returns>
        public static List<OpenAIFunctionDefinition> GetOpenAIFunctionDefinitions()
        {
            return new List<OpenAIFunctionDefinition>
            {
                new OpenAIFunctionDefinition
                {
                    Name = "CreatePen",
                    Description = "Create a CodePen pen using CodePen prefill API. Generates a URL that can be used to fork or view the pen.",
                    Parameters = new OpenAIFunctionParameters
                    {
                        Type = "object",
                        Properties = new Dictionary<string, object>
                        {
                            ["html"] = new { type = "string", description = "HTML content for CodePen" },
                            ["css"] = new { type = "string", description = "CSS content for CodePen" },
                            ["js"] = new { type = "string", description = "JavaScript content for CodePen" },
                            ["editors"] = new { type = "string", description = "Which editors to show (e.g., '101' for HTML+CSS, '111' for all three)", @default = "111" },
                            ["title"] = new { type = "string", description = "Optional title for CodePen" },
                            ["description"] = new { type = "string", description = "Optional description for CodePen" },
                            ["css_pre_processor"] = new { type = "string", description = "CSS preprocessor (e.g., 'scss', 'sass', 'less')" },
                            ["html_pre_processor"] = new { type = "string", description = "HTML preprocessor (e.g., 'slim', 'haml', 'pug')" },
                            ["js_pre_processor"] = new { type = "string", description = "JS preprocessor (e.g., 'coffeescript', 'typescript', 'babel')" },
                            ["css_external"] = new { type = "string", description = "External CSS resources (comma-separated URLs)" },
                            ["js_external"] = new { type = "string", description = "External JS resources (comma-separated URLs)" },
                            ["tags"] = new { type = "string", description = "Tags for pen (comma-separated)" }
                        },
                        Required = new[] { "editors" }
                    }
                },
                new OpenAIFunctionDefinition
                {
                    Name = "EmbedPen",
                    Description = "Generate CodePen embed HTML code for embedding Pens in websites.",
                    Parameters = new OpenAIFunctionParameters
                    {
                        Type = "object",
                        Properties = new Dictionary<string, object>
                        {
                            ["penId"] = new { type = "string", description = "The Pen ID or slug (e.g., 'abc123')" },
                            ["username"] = new { type = "string", description = "The username of Pen author (optional)" },
                            ["height"] = new { type = "integer", description = "Height of the embed in pixels", @default = 300 },
                            ["themeId"] = new { type = "string", description = "Theme ID or keyword ('light', 'dark', or numeric ID)" },
                            ["defaultTab"] = new { type = "string", description = "Default tab to show", @default = "result" },
                            ["editable"] = new { type = "boolean", description = "Whether the embed is editable", @default = false },
                            ["preview"] = new { type = "boolean", description = "Whether to use click-to-play preview mode", @default = false },
                            ["clickToLoad"] = new { type = "boolean", description = "Whether to use click-to-load mode", @default = false },
                            ["title"] = new { type = "string", description = "Optional title for the embed" },
                            ["description"] = new { type = "string", description = "Optional description for the embed" }
                        },
                        Required = new[] { "penId" }
                    }
                },
                new OpenAIFunctionDefinition
                {
                    Name = "OEmbedPen",
                    Description = "Generate CodePen OEmbed API URLs and optionally fetch OEmbed data.",
                    Parameters = new OpenAIFunctionParameters
                    {
                        Type = "object",
                        Properties = new Dictionary<string, object>
                        {
                            ["penUrl"] = new { type = "string", description = "The full CodePen Pen URL" },
                            ["format"] = new { type = "string", description = "Response format: 'json' or 'js' (JSONP)", @default = "json" },
                            ["callback"] = new { type = "string", description = "Callback function name for JSONP format" },
                            ["height"] = new { type = "integer", description = "Custom height for the embed iframe in pixels" },
                            ["fetch"] = new { type = "boolean", description = "Whether to fetch actual OEmbed data", @default = false }
                        },
                        Required = new[] { "penUrl" }
                    }
                },
                new OpenAIFunctionDefinition
                {
                    Name = "UrlExtensions",
                    Description = "Generate CodePen URL extensions for accessing raw code, screenshots, and custom editor layouts.",
                    Parameters = new OpenAIFunctionParameters
                    {
                        Type = "object",
                        Properties = new Dictionary<string, object>
                        {
                            ["penUrl"] = new { type = "string", description = "The full CodePen Pen URL" },
                            ["extensionType"] = new { type = "string", description = "Type of URL extension: 'code', 'screenshot', or 'editor'" },
                            ["codeType"] = new { type = "string", description = "Code type for raw/preprocessed code access (required when extensionType='code')" },
                            ["screenshotSize"] = new { type = "string", description = "Screenshot size: 'large' or 'small' (required when extensionType='screenshot')" },
                            ["layout"] = new { type = "string", description = "Editor layout: 'left', 'right', or 'top' (for extensionType='editor')" },
                            ["editors"] = new { type = "string", description = "Which editors to show as a 4-digit string (for extensionType='editor')" }
                        },
                        Required = new[] { "penUrl", "extensionType" }
                    }
                }
            };
        }

        /// <summary>
        /// Creates a new CodePenAgent instance with default settings.
        /// </summary>
        /// <returns>A new CodePenAgent instance.</returns>
        public static CodePenAgent CreateAgent()
        {
            return new CodePenAgent();
        }

        /// <summary>
        /// Creates a new CodePenAgent instance with a custom HttpClient.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance to use.</param>
        /// <returns>A new CodePenAgent instance.</returns>
        public static CodePenAgent CreateAgent(System.Net.Http.HttpClient httpClient)
        {
            return new CodePenAgent(httpClient);
        }
    }

    /// <summary>
    /// Metadata for a CodePenAgent function.
    /// </summary>
    public class FunctionMetadata
    {
        /// <summary>
        /// The name of function.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Description of what the function does.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// The input type for function.
        /// </summary>
        public Type InputType { get; set; } = typeof(object);

        /// <summary>
        /// The output type for function.
        /// </summary>
        public Type OutputType { get; set; } = typeof(object);

        /// <summary>
        /// Whether the function is asynchronous.
        /// </summary>
        public bool IsAsync { get; set; }
    }

    /// <summary>
    /// OpenAI function definition format.
    /// </summary>
    public class OpenAIFunctionDefinition
    {
        /// <summary>
        /// The name of function.
        /// </summary>
        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Description of function.
        /// </summary>
        [System.Text.Json.Serialization.JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// The parameters for function.
        /// </summary>
        [System.Text.Json.Serialization.JsonPropertyName("parameters")]
        public OpenAIFunctionParameters Parameters { get; set; } = new();
    }

    /// <summary>
    /// OpenAI function parameters format.
    /// </summary>
    public class OpenAIFunctionParameters
    {
        /// <summary>
        /// The type of parameters (usually "object").
        /// </summary>
        [System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "object";

        /// <summary>
        /// The properties of parameters.
        /// </summary>
        [System.Text.Json.Serialization.JsonPropertyName("properties")]
        public Dictionary<string, object> Properties { get; set; } = new();

        /// <summary>
        /// Required parameter names.
        /// </summary>
        [System.Text.Json.Serialization.JsonPropertyName("required")]
        public string[] Required { get; set; } = Array.Empty<string>();
    }
}
