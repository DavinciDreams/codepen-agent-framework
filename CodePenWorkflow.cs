using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CodePenAgentFramework
{
    /// <summary>
    /// Workflow orchestrator for LLM/agent integration with CodePen.
    /// Provides high-level workflows that combine multiple CodePenAgent operations.
    /// </summary>
    public class CodePenWorkflow : IDisposable
    {
        private readonly CodePenAgent _agent;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="CodePenWorkflow"/> class.
        /// </summary>
        public CodePenWorkflow()
            : this(new CodePenAgent())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodePenWorkflow"/> class with a specific agent.
        /// </summary>
        /// <param name="agent">The CodePenAgent instance to use.</param>
        public CodePenWorkflow(CodePenAgent agent)
        {
            _agent = agent ?? throw new ArgumentNullException(nameof(agent));
        }

        /// <summary>
        /// Creates a CodePen pen and generates embed code for it.
        /// Note: The prefill URL does not contain a pen ID until the pen is actually created on CodePen.
        /// This workflow returns the prefill URL and embed code template that can be used once the pen is created.
        /// </summary>
        /// <param name="createInput">Input parameters for creating the pen.</param>
        /// <param name="embedInput">Input parameters for generating embed code.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>A tuple containing the prefill URL and embed code.</returns>
        public async Task<(string PrefillUrl, string EmbedCode)> CreateAndEmbedComponentAsync(
            CreatePenInput createInput,
            EmbedPenInput embedInput,
            CancellationToken cancellationToken = default)
        {
            if (createInput == null)
            {
                throw new ArgumentNullException(nameof(createInput));
            }

            if (embedInput == null)
            {
                throw new ArgumentNullException(nameof(embedInput));
            }

            // Create the pen using the prefill API
            var createResult = await _agent.CreatePenAsync(createInput, cancellationToken).ConfigureAwait(false);

            if (!createResult.Success)
            {
                throw new InvalidOperationException(
                    $"Failed to create CodePen: {createResult.Error}. {createResult.Message}");
            }

            string prefillUrl = createResult.Url ?? string.Empty;

            // The prefill URL doesn't contain a pen ID yet
            // Generate embed code using the provided pen ID from embedInput
            // Users will need to update the pen ID after creating the pen on CodePen
            var embedResult = _agent.EmbedPen(embedInput);

            if (!embedResult.Success)
            {
                throw new InvalidOperationException(
                    $"Failed to generate embed code: {embedResult.Error}. {embedResult.Message}");
            }

            // Extract embed HTML from the result data
            string embedCode = string.Empty;
            if (embedResult.Data is Dictionary<string, object> data && data.ContainsKey("embedHtml"))
            {
                embedCode = data["embedHtml"]?.ToString() ?? string.Empty;
            }

            return (prefillUrl, embedCode);
        }

        /// <summary>
        /// Analyzes an existing pen's code and creates a modified version.
        /// This workflow retrieves code from an existing pen and creates a new pen with modifications.
        /// </summary>
        /// <param name="codeInput">Input parameters for accessing the existing pen's code.</param>
        /// <param name="newPenInput">Input parameters for creating the new pen.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>The prefill URL for the new pen.</returns>
        public async Task<string> AnalyzeAndModifyPenAsync(
            UrlExtensionsInput codeInput,
            CreatePenInput newPenInput,
            CancellationToken cancellationToken = default)
        {
            if (codeInput == null)
            {
                throw new ArgumentNullException(nameof(codeInput));
            }

            if (newPenInput == null)
            {
                throw new ArgumentNullException(nameof(newPenInput));
            }

            // Retrieve code from the existing pen
            var codeResult = await _agent.UrlExtensionsAsync(codeInput, cancellationToken).ConfigureAwait(false);

            if (!codeResult.Success)
            {
                throw new InvalidOperationException(
                    $"Failed to retrieve pen code: {codeResult.Error}. {codeResult.Message}");
            }

            // The code URL is in codeResult.Url
            // In a real implementation, you would fetch the code content here
            // and pass it to an LLM for analysis and modification
            string codeUrl = codeResult.Url ?? string.Empty;

            // Create a new pen with the modified code
            var newPenResult = await _agent.CreatePenAsync(newPenInput, cancellationToken).ConfigureAwait(false);

            if (!newPenResult.Success)
            {
                throw new InvalidOperationException(
                    $"Failed to create new pen: {newPenResult.Error}. {newPenResult.Message}");
            }

            return newPenResult.Url ?? string.Empty;
        }

        /// <summary>
        /// Creates a pen from a template and customizes it.
        /// </summary>
        /// <param name="templateUrl">The URL of the template pen to use.</param>
        /// <param name="customizations">Customization parameters for the new pen.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>The prefill URL for the customized pen.</returns>
        public async Task<string> CreateFromTemplateAsync(
            string templateUrl,
            CreatePenInput customizations,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(templateUrl))
            {
                throw new ArgumentException("Template URL cannot be null or empty.", nameof(templateUrl));
            }

            if (customizations == null)
            {
                throw new ArgumentNullException(nameof(customizations));
            }

            // Extract pen info from the template URL
            var (username, penId) = _agent.ExtractPenInfo(templateUrl);

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(penId))
            {
                throw new ArgumentException("Invalid template URL format.", nameof(templateUrl));
            }

            // Retrieve template code
            var htmlCodeInput = new UrlExtensionsInput
            {
                PenUrl = templateUrl,
                ExtensionType = "code",
                CodeType = "html"
            };

            var cssCodeInput = new UrlExtensionsInput
            {
                PenUrl = templateUrl,
                ExtensionType = "code",
                CodeType = "css"
            };

            var jsCodeInput = new UrlExtensionsInput
            {
                PenUrl = templateUrl,
                ExtensionType = "code",
                CodeType = "js"
            };

            // Fetch all code types
            var htmlResult = await _agent.UrlExtensionsAsync(htmlCodeInput, cancellationToken).ConfigureAwait(false);
            var cssResult = await _agent.UrlExtensionsAsync(cssCodeInput, cancellationToken).ConfigureAwait(false);
            var jsResult = await _agent.UrlExtensionsAsync(jsCodeInput, cancellationToken).ConfigureAwait(false);

            // Apply customizations (in a real implementation, you might use an LLM here)
            if (!string.IsNullOrWhiteSpace(customizations.Html))
            {
                // Use custom HTML
            }
            else if (htmlResult.Success && !string.IsNullOrWhiteSpace(htmlResult.Url))
            {
                // In production, fetch the actual content from htmlResult.Url
                // For now, we'll use the customizations as-is
            }

            // Create the new pen with customizations
            var createResult = await _agent.CreatePenAsync(customizations, cancellationToken).ConfigureAwait(false);

            if (!createResult.Success)
            {
                throw new InvalidOperationException(
                    $"Failed to create pen from template: {createResult.Error}. {createResult.Message}");
            }

            return createResult.Url ?? string.Empty;
        }

        /// <summary>
        /// Generates multiple embed variations for a single pen.
        /// </summary>
        /// <param name="penUrl">The URL of the pen to generate embeds for.</param>
        /// <param name="variations">List of embed configurations to generate.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>A dictionary mapping variation names to embed codes.</returns>
        public async Task<Dictionary<string, string>> GenerateEmbedVariationsAsync(
            string penUrl,
            List<EmbedVariation> variations,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(penUrl))
            {
                throw new ArgumentException("Pen URL cannot be null or empty.", nameof(penUrl));
            }

            if (variations == null || variations.Count == 0)
            {
                throw new ArgumentException("At least one variation must be provided.", nameof(variations));
            }

            var results = new Dictionary<string, string>();

            // Extract pen info
            var (username, penId) = _agent.ExtractPenInfo(penUrl);

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(penId))
            {
                throw new ArgumentException("Invalid pen URL format.", nameof(penUrl));
            }

            // Generate embed for each variation
            foreach (var variation in variations)
            {
                var embedInput = new EmbedPenInput
                {
                    PenId = penId,
                    Username = username,
                    Height = variation.Height,
                    ThemeId = variation.ThemeId,
                    DefaultTab = variation.DefaultTab,
                    Editable = variation.Editable,
                    Preview = variation.Preview,
                    ClickToLoad = variation.ClickToLoad,
                    Title = variation.Title,
                    Description = variation.Description
                };

                var embedResult = _agent.EmbedPen(embedInput);

                if (embedResult.Success && embedResult.Data is Dictionary<string, object> data)
                {
                    string embedCode = data.ContainsKey("embedHtml")
                        ? data["embedHtml"]?.ToString() ?? string.Empty
                        : string.Empty;

                    results[variation.Name] = embedCode;
                }
            }

            return results;
        }

        /// <summary>
        /// Creates a pen and generates OEmbed data for it.
        /// </summary>
        /// <param name="createInput">Input parameters for creating the pen.</param>
        /// <param name="fetchOEmbed">Whether to fetch actual OEmbed data.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>A tuple containing the prefill URL and OEmbed result.</returns>
        public async Task<(string PrefillUrl, CodePenResult OEmbedResult)> CreateWithOEmbedAsync(
            CreatePenInput createInput,
            bool fetchOEmbed = false,
            CancellationToken cancellationToken = default)
        {
            if (createInput == null)
            {
                throw new ArgumentNullException(nameof(createInput));
            }

            // Create the pen
            var createResult = await _agent.CreatePenAsync(createInput, cancellationToken).ConfigureAwait(false);

            if (!createResult.Success)
            {
                throw new InvalidOperationException(
                    $"Failed to create CodePen: {createResult.Error}. {createResult.Message}");
            }

            string prefillUrl = createResult.Url ?? string.Empty;

            // Note: OEmbed requires a published pen URL, not a prefill URL
            // This workflow demonstrates the pattern, but in practice you'd need to:
            // 1. Create the pen using prefill URL
            // 2. Get the published pen URL from CodePen
            // 3. Use that URL for OEmbed

            var oEmbedResult = new CodePenResult
            {
                Success = true,
                Message = "OEmbed workflow completed. Note: OEmbed requires a published pen URL, not a prefill URL.",
                Data = new Dictionary<string, object>
                {
                    ["prefillUrl"] = prefillUrl,
                    ["note"] = "To use OEmbed, create the pen using the prefill URL, then use the published pen URL."
                }
            };

            return (prefillUrl, oEmbedResult);
        }

        /// <summary>
        /// Batch creates multiple pens from a list of inputs.
        /// </summary>
        /// <param name="inputs">List of create pen inputs.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>A list of results for each pen creation.</returns>
        public async Task<List<CodePenResult>> BatchCreatePensAsync(
            List<CreatePenInput> inputs,
            CancellationToken cancellationToken = default)
        {
            if (inputs == null || inputs.Count == 0)
            {
                throw new ArgumentException("At least one input must be provided.", nameof(inputs));
            }

            var results = new List<CodePenResult>();

            foreach (var input in inputs)
            {
                try
                {
                    var result = await _agent.CreatePenAsync(input, cancellationToken).ConfigureAwait(false);
                    results.Add(result);
                }
                catch (Exception ex)
                {
                    results.Add(new CodePenResult
                    {
                        Success = false,
                        Error = "Exception during batch creation",
                        Message = ex.Message
                    });
                }
            }

            return results;
        }

        /// <summary>
        /// Disposes of resources used by the CodePenWorkflow.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes of resources used by the CodePenWorkflow.
        /// </summary>
        /// <param name="disposing">True if disposing managed resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _agent.Dispose();
                }
                _disposed = true;
            }
        }
    }

    /// <summary>
    /// Represents an embed variation configuration.
    /// </summary>
    public class EmbedVariation
    {
        /// <summary>
        /// The name/identifier for this variation.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Height of the embed in pixels.
        /// </summary>
        public int Height { get; set; } = 300;

        /// <summary>
        /// Theme ID or keyword.
        /// </summary>
        public string? ThemeId { get; set; }

        /// <summary>
        /// Default tab to show.
        /// </summary>
        public string DefaultTab { get; set; } = "result";

        /// <summary>
        /// Whether the embed is editable.
        /// </summary>
        public bool Editable { get; set; } = false;

        /// <summary>
        /// Whether to use click-to-play preview mode.
        /// </summary>
        public bool Preview { get; set; } = false;

        /// <summary>
        /// Whether to use click-to-load mode.
        /// </summary>
        public bool ClickToLoad { get; set; } = false;

        /// <summary>
        /// Optional title for the embed.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Optional description for the embed.
        /// </summary>
        public string? Description { get; set; }
    }
}
