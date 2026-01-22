using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CodePenAgentFramework;

namespace CodePenAgentFramework.Examples
{
    /// <summary>
    /// Sample usage examples for the CodePen Agent Framework.
    /// </summary>
    public class SampleUsage
    {
        /// <summary>
        /// Basic example of creating a CodePen pen.
        /// </summary>
        public static async Task BasicCreatePenExample()
        {
            Console.WriteLine("=== Basic Create Pen Example ===\n");

            using var agent = new CodePenAgent();

            var createInput = new CreatePenInput
            {
                Html = "<div class=\"container\">\n  <h1>Hello, CodePen!</h1>\n  <p>This is a sample pen created via API.</p>\n</div>",
                Css = ".container {\n  text-align: center;\n  padding: 2rem;\n  font-family: Arial, sans-serif;\n}\n\nh1 {\n  color: #333;\n}\n\np {\n  color: #666;\n}",
                Js = "console.log('Pen loaded successfully!');\n\nconst container = document.querySelector('.container');\ncontainer.addEventListener('click', () => {\n  alert('You clicked the container!');\n});",
                Editors = "111",
                Title = "Sample Pen",
                Description = "A sample pen created using the CodePen Agent Framework"
            };

            var result = await agent.CreatePenAsync(createInput);

            if (result.Success)
            {
                Console.WriteLine($"✓ Success: {result.Message}");
                Console.WriteLine($"✓ Prefill URL: {result.Url}");
                Console.WriteLine($"✓ Data: {System.Text.Json.JsonSerializer.Serialize(result.Data)}");
            }
            else
            {
                Console.WriteLine($"✗ Error: {result.Error}");
                Console.WriteLine($"✗ Message: {result.Message}");
            }
        }

        /// <summary>
        /// Example of generating embed code for a pen.
        /// </summary>
        public static void EmbedPenExample()
        {
            Console.WriteLine("\n=== Embed Pen Example ===\n");

            using var agent = new CodePenAgent();

            var embedInput = new EmbedPenInput
            {
                PenId = "abc123",
                Username = "username",
                Height = 400,
                ThemeId = "dark",
                DefaultTab = "result",
                Editable = false,
                Preview = false,
                Title = "My Embedded Pen",
                Description = "This is an embedded CodePen pen"
            };

            var result = agent.EmbedPen(embedInput);

            if (result.Success && result.Data is Dictionary<string, object> data)
            {
                Console.WriteLine($"✓ Success: {result.Message}");
                Console.WriteLine($"✓ Pen URL: {data["penUrl"]}");
                Console.WriteLine($"✓ Embed URL: {data["embedUrl"]}");
                Console.WriteLine("\n--- Iframe Embed HTML ---");
                Console.WriteLine(data["embedHtml"]);
                Console.WriteLine("\n--- Script Embed HTML ---");
                Console.WriteLine(data["scriptEmbedHtml"]);
            }
            else
            {
                Console.WriteLine($"✗ Error: {result.Error}");
                Console.WriteLine($"✗ Message: {result.Message}");
            }
        }

        /// <summary>
        /// Example of fetching OEmbed data.
        /// </summary>
        public static async Task OEmbedExample()
        {
            Console.WriteLine("\n=== OEmbed Example ===\n");

            using var agent = new CodePenAgent();

            var oembedInput = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Format = "json",
                Height = 400,
                Fetch = true
            };

            var result = await agent.OEmbedPenAsync(oembedInput);

            if (result.Success)
            {
                Console.WriteLine($"✓ Success: {result.Message}");
                Console.WriteLine($"✓ OEmbed URL: {result.Url}");
                Console.WriteLine($"✓ Data: {System.Text.Json.JsonSerializer.Serialize(result.Data)}");
            }
            else
            {
                Console.WriteLine($"✗ Error: {result.Error}");
                Console.WriteLine($"✗ Message: {result.Message}");
            }
        }

        /// <summary>
        /// Example of using URL extensions.
        /// </summary>
        public static async Task UrlExtensionsExample()
        {
            Console.WriteLine("\n=== URL Extensions Example ===\n");

            using var agent = new CodePenAgent();

            var penUrl = "https://codepen.io/username/pen/abc123";

            // Access raw HTML code
            var htmlInput = new UrlExtensionsInput
            {
                PenUrl = penUrl,
                ExtensionType = "code",
                CodeType = "html"
            };

            var htmlResult = await agent.UrlExtensionsAsync(htmlInput);

            if (htmlResult.Success)
            {
                Console.WriteLine($"✓ HTML Code URL: {htmlResult.Url}");
            }

            // Access screenshot
            var screenshotInput = new UrlExtensionsInput
            {
                PenUrl = penUrl,
                ExtensionType = "screenshot",
                ScreenshotSize = "large"
            };

            var screenshotResult = await agent.UrlExtensionsAsync(screenshotInput);

            if (screenshotResult.Success)
            {
                Console.WriteLine($"✓ Screenshot URL: {screenshotResult.Url}");
            }

            // Custom editor layout
            var editorInput = new UrlExtensionsInput
            {
                PenUrl = penUrl,
                ExtensionType = "editor",
                Layout = "left",
                Editors = "1010"
            };

            var editorResult = await agent.UrlExtensionsAsync(editorInput);

            if (editorResult.Success)
            {
                Console.WriteLine($"✓ Editor URL: {editorResult.Url}");
                Console.WriteLine($"✓ Additional URLs: {System.Text.Json.JsonSerializer.Serialize(editorResult.Data)}");
            }
        }

        /// <summary>
        /// Example of using workflows.
        /// </summary>
        public static async Task WorkflowExample()
        {
            Console.WriteLine("\n=== Workflow Example ===\n");

            using var workflow = new CodePenWorkflow();

            var createInput = new CreatePenInput
            {
                Html = "<div class=\"box\">Animated Box</div>",
                Css = ".box {\n  width: 100px;\n  height: 100px;\n  background: linear-gradient(45deg, #f06, #4a90e2);\n  animation: rotate 2s linear infinite;\n}\n\n@keyframes rotate {\n  from { transform: rotate(0deg); }\n  to { transform: rotate(360deg); }\n}",
                Js = "",
                Editors = "110",
                Title = "Animated Box"
            };

            var embedInput = new EmbedPenInput
            {
                PenId = "new-pen-id", // Would be updated after pen creation
                Height = 300,
                ThemeId = "light",
                DefaultTab = "result"
            };

            try
            {
                var (prefillUrl, embedCode) = await workflow.CreateAndEmbedComponentAsync(
                    createInput,
                    embedInput
                );

                Console.WriteLine($"✓ Prefill URL: {prefillUrl}");
                Console.WriteLine($"✓ Embed Code: {embedCode.Substring(0, Math.Min(100, embedCode.Length))}...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Example of generating multiple embed variations.
        /// </summary>
        public static async Task EmbedVariationsExample()
        {
            Console.WriteLine("\n=== Embed Variations Example ===\n");

            using var workflow = new CodePenWorkflow();

            var penUrl = "https://codepen.io/username/pen/abc123";

            var variations = new List<EmbedVariation>
            {
                new() { Name = "Small Light", Height = 300, ThemeId = "light" },
                new() { Name = "Large Dark", Height = 600, ThemeId = "dark" },
                new() { Name = "Editable", Height = 400, Editable = true },
                new() { Name = "Preview", Height = 350, Preview = true }
            };

            try
            {
                var embeds = await workflow.GenerateEmbedVariationsAsync(penUrl, variations);

                foreach (var embed in embeds)
                {
                    Console.WriteLine($"\n--- {embed.Key} ---");
                    Console.WriteLine(embed.Value.Substring(0, Math.Min(150, embed.Value.Length)) + "...");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Example of using preprocessors and external resources.
        /// </summary>
        public static async Task AdvancedCreatePenExample()
        {
            Console.WriteLine("\n=== Advanced Create Pen Example ===\n");

            using var agent = new CodePenAgent();

            var createInput = new CreatePenInput
            {
                Html = "<div class=\"container\">\n  <h1>{{title}}</h1>\n  <p>{{content}}</p>\n</div>",
                Css = "$primary: #3498db;\n\n.container {\n  background: $primary;\n  padding: 2rem;\n  color: white;\n}",
                Js = "import { hello } from './utils.js';\n\nhello();",
                Editors = "111",
                Title = "Advanced Pen with Preprocessors",
                Description = "A pen demonstrating SCSS and ES6 modules",
                CssPreProcessor = "scss",
                HtmlPreProcessor = "none",
                JsPreProcessor = "babel",
                CssExternal = "https://cdnjs.cloudflare.com/ajax/libs/normalize/8.0.1/normalize.min.css",
                JsExternal = "https://cdn.jsdelivr.net/npm/lodash@4.17.21/lodash.min.js",
                Tags = "scss,babel,advanced"
            };

            var result = await agent.CreatePenAsync(createInput);

            if (result.Success)
            {
                Console.WriteLine($"✓ Success: {result.Message}");
                Console.WriteLine($"✓ Prefill URL: {result.Url}");
            }
            else
            {
                Console.WriteLine($"✗ Error: {result.Error}");
                Console.WriteLine($"✗ Message: {result.Message}");
            }
        }

        /// <summary>
        /// Example of framework integration.
        /// </summary>
        public static void FrameworkIntegrationExample()
        {
            Console.WriteLine("\n=== Framework Integration Example ===\n");

            // Get function metadata
            var functions = CodePenSkillRegistration.GetFunctionMetadata();

            Console.WriteLine("Available Functions:");
            foreach (var func in functions)
            {
                Console.WriteLine($"\n  Name: {func.Value.Name}");
                Console.WriteLine($"  Description: {func.Value.Description}");
                Console.WriteLine($"  Input Type: {func.Value.InputType.Name}");
                Console.WriteLine($"  Output Type: {func.Value.OutputType.Name}");
                Console.WriteLine($"  Is Async: {func.Value.IsAsync}");
            }

            // Get OpenAI function definitions
            var openaiFunctions = CodePenSkillRegistration.GetOpenAIFunctionDefinitions();

            Console.WriteLine("\n\nOpenAI Function Definitions:");
            foreach (var func in openaiFunctions)
            {
                Console.WriteLine($"\n  Name: {func.Name}");
                Console.WriteLine($"  Description: {func.Description}");
            }
        }

        /// <summary>
        /// Run all examples.
        /// </summary>
        public static async Task RunAllExamples()
        {
            try
            {
                await BasicCreatePenExample();
                EmbedPenExample();
                await OEmbedExample();
                await UrlExtensionsExample();
                await WorkflowExample();
                await EmbedVariationsExample();
                await AdvancedCreatePenExample();
                FrameworkIntegrationExample();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Example failed: {ex.Message}");
            }
        }
    }
}
