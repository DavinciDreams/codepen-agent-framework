using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CodePenAgentFramework
{
    /// <summary>
    /// Input parameters for creating a CodePen pen using the prefill API.
    /// </summary>
    public class CreatePenInput
    {
        /// <summary>
        /// HTML content for the CodePen.
        /// </summary>
        [JsonPropertyName("html")]
        public string Html { get; set; } = string.Empty;

        /// <summary>
        /// CSS content for the CodePen.
        /// </summary>
        [JsonPropertyName("css")]
        public string Css { get; set; } = string.Empty;

        /// <summary>
        /// JavaScript content for the CodePen.
        /// </summary>
        [JsonPropertyName("js")]
        public string Js { get; set; } = string.Empty;

        /// <summary>
        /// Which editors to show (e.g., "101" for HTML+CSS, "111" for all three, "010" for CSS only, "001" for JS only).
        /// </summary>
        [JsonPropertyName("editors")]
        public string Editors { get; set; } = "111";

        /// <summary>
        /// Optional title for the CodePen.
        /// </summary>
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Optional description for the CodePen.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// CSS preprocessors (e.g., "none", "scss", "sass", "less", "stylus", "postcss").
        /// </summary>
        [JsonPropertyName("css_pre_processor")]
        public string? CssPreProcessor { get; set; }

        /// <summary>
        /// HTML preprocessors (e.g., "none", "slim", "haml", "pug", "markdown").
        /// </summary>
        [JsonPropertyName("html_pre_processor")]
        public string? HtmlPreProcessor { get; set; }

        /// <summary>
        /// JS preprocessors (e.g., "none", "coffeescript", "livescript", "typescript", "babel").
        /// </summary>
        [JsonPropertyName("js_pre_processor")]
        public string? JsPreProcessor { get; set; }

        /// <summary>
        /// External CSS resources (comma-separated URLs).
        /// </summary>
        [JsonPropertyName("css_external")]
        public string? CssExternal { get; set; }

        /// <summary>
        /// External JS resources (comma-separated URLs).
        /// </summary>
        [JsonPropertyName("js_external")]
        public string? JsExternal { get; set; }

        /// <summary>
        /// Tags for the pen (comma-separated).
        /// </summary>
        [JsonPropertyName("tags")]
        public string? Tags { get; set; }
    }

    /// <summary>
    /// Input parameters for generating CodePen embed HTML code.
    /// </summary>
    public class EmbedPenInput
    {
        /// <summary>
        /// The Pen ID or slug (e.g., "abc123" from codepen.io/username/pen/abc123).
        /// </summary>
        [JsonPropertyName("penId")]
        public string PenId { get; set; } = string.Empty;

        /// <summary>
        /// The username of the Pen author (optional if penId includes full path).
        /// </summary>
        [JsonPropertyName("username")]
        public string? Username { get; set; }

        /// <summary>
        /// Height of the embed in pixels (default: 300).
        /// </summary>
        [JsonPropertyName("height")]
        public int Height { get; set; } = 300;

        /// <summary>
        /// Theme ID or keyword ("light", "dark", or numeric ID).
        /// </summary>
        [JsonPropertyName("themeId")]
        public string? ThemeId { get; set; }

        /// <summary>
        /// Default tab to show (e.g., "result", "html,result", "css,result", "js,result").
        /// </summary>
        [JsonPropertyName("defaultTab")]
        public string DefaultTab { get; set; } = "result";

        /// <summary>
        /// Whether the embed is editable (default: false).
        /// </summary>
        [JsonPropertyName("editable")]
        public bool Editable { get; set; } = false;

        /// <summary>
        /// Whether to use click-to-play preview mode (default: false).
        /// </summary>
        [JsonPropertyName("preview")]
        public bool Preview { get; set; } = false;

        /// <summary>
        /// Whether to use click-to-load mode (default: false).
        /// </summary>
        [JsonPropertyName("clickToLoad")]
        public bool ClickToLoad { get; set; } = false;

        /// <summary>
        /// Optional title for the embed.
        /// </summary>
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Optional description for the embed.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// Input parameters for CodePen OEmbed API calls.
    /// </summary>
    public class OEmbedPenInput
    {
        /// <summary>
        /// The full CodePen Pen URL (e.g., "https://codepen.io/username/pen/abc123").
        /// </summary>
        [JsonPropertyName("penUrl")]
        public string PenUrl { get; set; } = string.Empty;

        /// <summary>
        /// Response format: "json" or "js" (JSONP).
        /// </summary>
        [JsonPropertyName("format")]
        public string Format { get; set; } = "json";

        /// <summary>
        /// Callback function name for JSONP format (required when format="js").
        /// </summary>
        [JsonPropertyName("callback")]
        public string? Callback { get; set; }

        /// <summary>
        /// Custom height for the embed iframe in pixels.
        /// </summary>
        [JsonPropertyName("height")]
        public int? Height { get; set; }

        /// <summary>
        /// Whether to fetch the actual OEmbed data from CodePen API (default: false).
        /// </summary>
        [JsonPropertyName("fetch")]
        public bool Fetch { get; set; } = false;
    }

    /// <summary>
    /// Input parameters for CodePen URL extensions.
    /// </summary>
    public class UrlExtensionsInput
    {
        /// <summary>
        /// The full CodePen Pen URL (e.g., "https://codepen.io/username/pen/abc123").
        /// </summary>
        [JsonPropertyName("penUrl")]
        public string PenUrl { get; set; } = string.Empty;

        /// <summary>
        /// Type of URL extension: "code" for raw/preprocessed code, "screenshot" for images, "editor" for editor layout.
        /// </summary>
        [JsonPropertyName("extensionType")]
        public string ExtensionType { get; set; } = string.Empty;

        /// <summary>
        /// Code type for raw/preprocessed code access (required when extensionType="code").
        /// </summary>
        [JsonPropertyName("codeType")]
        public string? CodeType { get; set; }

        /// <summary>
        /// Screenshot size: "large" or "small" (required when extensionType="screenshot").
        /// </summary>
        [JsonPropertyName("screenshotSize")]
        public string? ScreenshotSize { get; set; }

        /// <summary>
        /// Editor layout: "left", "right", or "top" (for extensionType="editor").
        /// </summary>
        [JsonPropertyName("layout")]
        public string? Layout { get; set; }

        /// <summary>
        /// Which editors to show as a 4-digit string (e.g., "1010" for HTML+JS, "1111" for all editors including console).
        /// First digit: HTML, second: CSS, third: JS, fourth: console (for extensionType="editor").
        /// </summary>
        [JsonPropertyName("editors")]
        public string? Editors { get; set; }
    }

    /// <summary>
    /// Result object for CodePen operations.
    /// </summary>
    public class CodePenResult
    {
        /// <summary>
        /// Indicates whether the operation was successful.
        /// </summary>
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        /// <summary>
        /// Error message if the operation failed.
        /// </summary>
        [JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Human-readable message about the operation result.
        /// </summary>
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The generated URL (available on success).
        /// </summary>
        [JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Additional data returned by the operation.
        /// </summary>
        [JsonPropertyName("data")]
        public object? Data { get; set; }
    }

    /// <summary>
    /// Main agent class for interacting with CodePen API.
    /// Provides methods for creating pens, generating embeds, accessing OEmbed data, and using URL extensions.
    /// </summary>
    public class CodePenAgent : IDisposable
    {
        private readonly HttpClient _httpClient;
        private const string CodepenPrefillBaseUrl = "https://codepen.io/pen/define/";
        private const string CodepenOembedBaseUrl = "https://codepen.io/api/oembed";
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="CodePenAgent"/> class.
        /// </summary>
        public CodePenAgent()
            : this(new HttpClient())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodePenAgent"/> class with a specific HttpClient.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance to use for API calls.</param>
        public CodePenAgent(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /// <summary>
        /// Creates a CodePen pen using the CodePen prefill API.
        /// Generates a URL that can be used to fork or view the pen.
        /// </summary>
        /// <param name="input">The input parameters for creating the CodePen.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>A result object containing the prefill URL and operation status.</returns>
        public async Task<CodePenResult> CreatePenAsync(CreatePenInput input, CancellationToken cancellationToken = default)
        {
            try
            {
                // Defensive check: At least one content type should be provided
                if (string.IsNullOrWhiteSpace(input.Html) &&
                    string.IsNullOrWhiteSpace(input.Css) &&
                    string.IsNullOrWhiteSpace(input.Js))
                {
                    return new CodePenResult
                    {
                        Success = false,
                        Error = "No content provided",
                        Message = "At least one of html, css, or js must be provided."
                    };
                }

                // Validate editors parameter (should be 3 digits of 0s and 1s)
                if (string.IsNullOrWhiteSpace(input.Editors) ||
                    input.Editors.Length != 3 ||
                    !Regex.IsMatch(input.Editors, "^[01]{3}$"))
                {
                    return new CodePenResult
                    {
                        Success = false,
                        Error = "Invalid editors parameter",
                        Message = "The \"editors\" parameter must be a 3-digit string of 0s and 1s (e.g., \"101\", \"111\", \"010\")."
                    };
                }

                // Build the data object for the prefill API
                var data = new Dictionary<string, string>();

                if (!string.IsNullOrWhiteSpace(input.Html))
                {
                    data["html"] = input.Html;
                }

                if (!string.IsNullOrWhiteSpace(input.Css))
                {
                    data["css"] = input.Css;
                }

                if (!string.IsNullOrWhiteSpace(input.Js))
                {
                    data["js"] = input.Js;
                }

                if (!string.IsNullOrWhiteSpace(input.Title))
                {
                    data["title"] = input.Title;
                }

                if (!string.IsNullOrWhiteSpace(input.Description))
                {
                    data["description"] = input.Description;
                }

                data["editors"] = input.Editors;

                // Add optional preprocessor settings
                if (!string.IsNullOrWhiteSpace(input.CssPreProcessor))
                {
                    data["css_pre_processor"] = input.CssPreProcessor;
                }

                if (!string.IsNullOrWhiteSpace(input.HtmlPreProcessor))
                {
                    data["html_pre_processor"] = input.HtmlPreProcessor;
                }

                if (!string.IsNullOrWhiteSpace(input.JsPreProcessor))
                {
                    data["js_pre_processor"] = input.JsPreProcessor;
                }

                if (!string.IsNullOrWhiteSpace(input.CssExternal))
                {
                    data["css_external"] = input.CssExternal;
                }

                if (!string.IsNullOrWhiteSpace(input.JsExternal))
                {
                    data["js_external"] = input.JsExternal;
                }

                if (!string.IsNullOrWhiteSpace(input.Tags))
                {
                    data["tags"] = input.Tags;
                }

                // URL-encode the data parameter
                var options = new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                string jsonData = JsonSerializer.Serialize(data, options);
                string dataParam = Uri.EscapeDataString(jsonData);

                // Build the prefill URL
                string prefillUrl = $"{CodepenPrefillBaseUrl}?data={dataParam}";

                return new CodePenResult
                {
                    Success = true,
                    Message = "CodePen prefill URL generated successfully",
                    Url = prefillUrl,
                    Data = data
                };
            }
            catch (OperationCanceledException)
            {
                return new CodePenResult
                {
                    Success = false,
                    Error = "Operation cancelled",
                    Message = "The operation was cancelled."
                };
            }
            catch (Exception ex)
            {
                return new CodePenResult
                {
                    Success = false,
                    Error = "Failed to generate CodePen URL",
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// Generates CodePen embed HTML code for embedding Pens in websites.
        /// Supports customization of theme, height, default tabs, editable mode, and preview mode.
        /// </summary>
        /// <param name="input">The input parameters for generating the embed.</param>
        /// <returns>A result object containing the embed HTML and operation status.</returns>
        public CodePenResult EmbedPen(EmbedPenInput input)
        {
            try
            {
                // Validate penId
                if (string.IsNullOrWhiteSpace(input.PenId))
                {
                    return new CodePenResult
                    {
                        Success = false,
                        Error = "Invalid penId",
                        Message = "A valid penId is required."
                    };
                }

                // Build the embed URL parameters
                var queryParams = new List<string>
                {
                    $"default-tab={Uri.EscapeDataString(input.DefaultTab)}"
                };

                if (!string.IsNullOrWhiteSpace(input.ThemeId))
                {
                    queryParams.Add($"theme-id={Uri.EscapeDataString(input.ThemeId)}");
                }

                if (input.Editable)
                {
                    queryParams.Add("editable=true");
                }

                if (input.Preview)
                {
                    queryParams.Add("preview=true");
                }

                if (input.ClickToLoad)
                {
                    queryParams.Add("click-to-load=true");
                }

                // Build query string
                string queryString = string.Join("&", queryParams);

                // Determine the pen URL
                string penUrl = !string.IsNullOrWhiteSpace(input.Username)
                    ? $"https://codepen.io/{input.Username}/pen/{input.PenId}"
                    : $"https://codepen.io/pen/{input.PenId}";

                // Build the embed URL
                string embedUrl = $"{penUrl}?{queryString}";

                // Generate the iframe-based embed HTML
                string embedHtml = $@"<iframe 
  src=""{embedUrl}"" 
  title=""{input.Title ?? "CodePen Embed"}"" 
  style=""height: {input.Height}px; width: 100%; border: 0; overflow: hidden;""
  sandbox=""allow-forms allow-modals allow-popups allow-presentation allow-same-origin allow-scripts""
  {(string.IsNullOrWhiteSpace(input.Description) ? "" : $"aria-description=\"{input.Description}\"")}>
</iframe>";

                // Also provide the script-based embed option (alternative method)
                string scriptEmbedHtml = $@"<p class=""codepen"" 
  data-height=""{input.Height}"" 
  data-default-tab=""{input.DefaultTab}"" 
  data-slug-hash=""{input.PenId}"" 
  {(string.IsNullOrWhiteSpace(input.Username) ? "" : $"data-user=\"{input.Username}\" ")}
  {(string.IsNullOrWhiteSpace(input.ThemeId) ? "" : $"data-theme-id=\"{input.ThemeId}\" ")}
  {(input.Editable ? "data-editable=\"true\" " : "")}
  {(input.Preview ? "data-preview=\"true\" " : "")}
  {(string.IsNullOrWhiteSpace(input.Title) ? "" : $"data-title=\"{input.Title}\" ")}
  {(string.IsNullOrWhiteSpace(input.Description) ? "" : $"data-description=\"{input.Description}\" ")}
  style=""height: {input.Height}px; box-sizing: border-box; display: flex; align-items: center; justify-content: center; border: 2px solid; margin: 1em 0; padding: 1em;"">
  <span>See the Pen <a href=""{penUrl}"">{input.Title ?? "Untitled"}</a> by {input.Username ?? "Anonymous"} (<a href=""https://codepen.io/{input.Username ?? ""}"">@{input.Username ?? ""}</a>)
  on <a href=""https://codepen.io"">CodePen</a>.</span>
</p>
<script async src=""https://public.codepenassets.com/embed/ei.js""></script>";

                var embedData = new Dictionary<string, object>
                {
                    ["penUrl"] = penUrl,
                    ["embedUrl"] = embedUrl,
                    ["embedHtml"] = embedHtml,
                    ["scriptEmbedHtml"] = scriptEmbedHtml,
                    ["options"] = new Dictionary<string, object>
                    {
                        ["height"] = input.Height,
                        ["themeId"] = input.ThemeId,
                        ["defaultTab"] = input.DefaultTab,
                        ["editable"] = input.Editable,
                        ["preview"] = input.Preview
                    }
                };

                return new CodePenResult
                {
                    Success = true,
                    Message = "CodePen embed HTML generated successfully",
                    Url = embedUrl,
                    Data = embedData
                };
            }
            catch (Exception ex)
            {
                return new CodePenResult
                {
                    Success = false,
                    Error = "Failed to generate CodePen embed",
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// Generates CodePen OEmbed API URLs and optionally fetches OEmbed data.
        /// OEmbed allows automatic embedding of CodePen Pens in platforms like WordPress, Medium, and Notion.
        /// </summary>
        /// <param name="input">The input parameters for OEmbed operation.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>A result object containing the OEmbed URL or data and operation status.</returns>
        public async Task<CodePenResult> OEmbedPenAsync(OEmbedPenInput input, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate penUrl
                if (string.IsNullOrWhiteSpace(input.PenUrl))
                {
                    return new CodePenResult
                    {
                        Success = false,
                        Error = "Invalid penUrl",
                        Message = "A valid penUrl is required."
                    };
                }

                // Validate callback for JSONP format
                if (input.Format.Equals("js", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(input.Callback))
                {
                    return new CodePenResult
                    {
                        Success = false,
                        Error = "Missing callback",
                        Message = "A callback function name is required when format=\"js\" (JSONP)."
                    };
                }

                // Build the OEmbed API URL
                var queryParams = new List<string>
                {
                    $"url={Uri.EscapeDataString(input.PenUrl)}",
                    $"format={Uri.EscapeDataString(input.Format)}"
                };

                if (!string.IsNullOrWhiteSpace(input.Callback))
                {
                    queryParams.Add($"callback={Uri.EscapeDataString(input.Callback)}");
                }

                if (input.Height.HasValue)
                {
                    queryParams.Add($"height={input.Height.Value}");
                }

                // Build query string
                string queryString = string.Join("&", queryParams);
                string oembedUrl = $"{CodepenOembedBaseUrl}?{queryString}";

                // If fetch is true, make the actual API call
                if (input.Fetch)
                {
                    try
                    {
                        var response = await _httpClient.GetAsync(oembedUrl, cancellationToken).ConfigureAwait(false);

                        if (!response.IsSuccessStatusCode)
                        {
                            return new CodePenResult
                            {
                                Success = false,
                                Error = "API request failed",
                                Message = $"CodePen API returned status {response.StatusCode}: {response.ReasonPhrase}",
                                Url = oembedUrl
                            };
                        }

                        string content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                        object data;

                        // Try to parse as JSON
                        try
                        {
                            data = JsonSerializer.Deserialize<object>(content, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            })!;
                        }
                        catch
                        {
                            // If not JSON, return as string
                            data = content;
                        }

                        return new CodePenResult
                        {
                            Success = true,
                            Message = "OEmbed data fetched successfully",
                            Url = oembedUrl,
                            Data = data
                        };
                    }
                    catch (OperationCanceledException)
                    {
                        return new CodePenResult
                        {
                            Success = false,
                            Error = "Operation cancelled",
                            Message = "The fetch operation was cancelled."
                        };
                    }
                    catch (HttpRequestException ex)
                    {
                        return new CodePenResult
                        {
                            Success = false,
                            Error = "Failed to fetch OEmbed data",
                            Message = ex.Message,
                            Url = oembedUrl
                        };
                    }
                }

                // Return just the URL without fetching
                var parameters = new Dictionary<string, object>
                {
                    ["url"] = input.PenUrl,
                    ["format"] = input.Format,
                    ["callback"] = input.Callback,
                    ["height"] = input.Height
                };

                return new CodePenResult
                {
                    Success = true,
                    Message = "OEmbed URL generated successfully",
                    Url = oembedUrl,
                    Data = parameters
                };
            }
            catch (OperationCanceledException)
            {
                return new CodePenResult
                {
                    Success = false,
                    Error = "Operation cancelled",
                    Message = "The operation was cancelled."
                };
            }
            catch (Exception ex)
            {
                return new CodePenResult
                {
                    Success = false,
                    Error = "Failed to generate OEmbed URL",
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// Generates CodePen URL extensions for accessing raw code, preprocessed code, screenshots, and custom editor layouts.
        /// Useful for linking code between Pens or getting Pen assets.
        /// </summary>
        /// <param name="input">The input parameters for URL extension.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
        /// <returns>A result object containing the extended URL and operation status.</returns>
        public async Task<CodePenResult> UrlExtensionsAsync(UrlExtensionsInput input, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate penUrl
                if (string.IsNullOrWhiteSpace(input.PenUrl))
                {
                    return new CodePenResult
                    {
                        Success = false,
                        Error = "Invalid penUrl",
                        Message = "A valid penUrl is required."
                    };
                }

                // Parse the pen URL to extract username and slug
                var match = Regex.Match(input.PenUrl, @"https?://codepen\.io/([^/]+)/pen/([^/?]+)");
                if (!match.Success)
                {
                    return new CodePenResult
                    {
                        Success = false,
                        Error = "Invalid penUrl format",
                        Message = "The penUrl must be in the format: https://codepen.io/username/pen/slug"
                    };
                }

                string username = match.Groups[1].Value;
                string slug = match.Groups[2].Value;
                string baseUrl = $"https://codepen.io/{username}/pen/{slug}";

                string resultUrl;
                string description;
                var additionalUrls = new Dictionary<string, string>();

                switch (input.ExtensionType.ToLowerInvariant())
                {
                    case "code":
                        if (string.IsNullOrWhiteSpace(input.CodeType))
                        {
                            return new CodePenResult
                            {
                                Success = false,
                                Error = "Missing codeType",
                                Message = "codeType is required when extensionType=\"code\""
                            };
                        }
                        resultUrl = $"{baseUrl}.{input.CodeType.ToLower()}";
                        description = $"Access {input.CodeType.ToUpper()} code";

                        // Also provide the processed version if applicable
                        var preprocessors = new[] { "scss", "sass", "less", "stylus", "postcss" };
                        if (Array.Exists(preprocessors, p => p.Equals(input.CodeType, StringComparison.OrdinalIgnoreCase)))
                        {
                            additionalUrls["processedCss"] = $"{baseUrl}.css";
                        }

                        var htmlPreprocessors = new[] { "markdown", "slim", "haml", "pug" };
                        if (Array.Exists(htmlPreprocessors, p => p.Equals(input.CodeType, StringComparison.OrdinalIgnoreCase)))
                        {
                            additionalUrls["processedHtml"] = $"{baseUrl}.html";
                        }

                        var jsPreprocessors = new[] { "coffeescript", "livescript", "typescript", "babel" };
                        if (Array.Exists(jsPreprocessors, p => p.Equals(input.CodeType, StringComparison.OrdinalIgnoreCase)))
                        {
                            additionalUrls["processedJs"] = $"{baseUrl}.js";
                        }
                        break;

                    case "screenshot":
                        if (string.IsNullOrWhiteSpace(input.ScreenshotSize))
                        {
                            return new CodePenResult
                            {
                                Success = false,
                                Error = "Missing screenshotSize",
                                Message = "screenshotSize is required when extensionType=\"screenshot\""
                            };
                        }
                        resultUrl = $"{baseUrl}/image/{input.ScreenshotSize.ToLower()}.png";
                        description = $"Access {input.ScreenshotSize.ToLower()} screenshot image";

                        // Also provide the other size
                        string otherSize = input.ScreenshotSize.Equals("large", StringComparison.OrdinalIgnoreCase) ? "small" : "large";
                        additionalUrls[$"{otherSize}Screenshot"] = $"{baseUrl}/image/{otherSize}.png";
                        break;

                    case "editor":
                        var editorParams = new List<string>();

                        if (!string.IsNullOrWhiteSpace(input.Layout))
                        {
                            editorParams.Add($"layout={input.Layout.ToLower()}");
                        }

                        if (!string.IsNullOrWhiteSpace(input.Editors))
                        {
                            // Validate editors format (4 digits of 0s and 1s)
                            if (!Regex.IsMatch(input.Editors, "^[01]{4}$"))
                            {
                                return new CodePenResult
                                {
                                    Success = false,
                                    Error = "Invalid editors parameter",
                                    Message = "The \"editors\" parameter must be a 4-digit string of 0s and 1s (e.g., \"1010\", \"1111\")."
                                };
                            }
                            editorParams.Add($"editors={input.Editors}");
                        }

                        resultUrl = editorParams.Count > 0 ? $"{baseUrl}?{string.Join("&", editorParams)}" : baseUrl;
                        description = "Open Pen editor with custom layout";

                        // Provide some common editor configurations
                        additionalUrls["allEditorsOpen"] = $"{baseUrl}?editors=1111";
                        additionalUrls["htmlOnly"] = $"{baseUrl}?editors=1000";
                        additionalUrls["cssOnly"] = $"{baseUrl}?editors=0100";
                        additionalUrls["jsOnly"] = $"{baseUrl}?editors=0010";
                        additionalUrls["htmlCss"] = $"{baseUrl}?editors=1100";
                        additionalUrls["htmlJs"] = $"{baseUrl}?editors=1010";
                        additionalUrls["cssJs"] = $"{baseUrl}?editors=0110";
                        break;

                    default:
                        return new CodePenResult
                        {
                            Success = false,
                            Error = "Invalid extensionType",
                            Message = "extensionType must be one of: \"code\", \"screenshot\", \"editor\""
                        };
                }

                var extensionData = new Dictionary<string, object>
                {
                    ["extensionType"] = input.ExtensionType,
                    ["description"] = description,
                    ["additionalUrls"] = additionalUrls,
                    ["penInfo"] = new Dictionary<string, string>
                    {
                        ["username"] = username,
                        ["slug"] = slug,
                        ["baseUrl"] = baseUrl
                    }
                };

                return new CodePenResult
                {
                    Success = true,
                    Message = $"{description} URL generated successfully",
                    Url = resultUrl,
                    Data = extensionData
                };
            }
            catch (OperationCanceledException)
            {
                return new CodePenResult
                {
                    Success = false,
                    Error = "Operation cancelled",
                    Message = "The operation was cancelled."
                };
            }
            catch (Exception ex)
            {
                return new CodePenResult
                {
                    Success = false,
                    Error = "Failed to generate URL extension",
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// Extracts the pen ID from a CodePen prefill URL.
        /// </summary>
        /// <param name="prefillUrl">The prefill URL generated by CreatePenAsync.</param>
        /// <returns>The pen ID or null if extraction fails.</returns>
        public string? ExtractPenId(string prefillUrl)
        {
            if (string.IsNullOrWhiteSpace(prefillUrl))
            {
                return null;
            }

            // The prefill URL doesn't contain a pen ID until the pen is actually created on CodePen
            // This method is provided for future use when pen creation API is available
            return null;
        }

        /// <summary>
        /// Extracts the pen ID and username from a full CodePen URL.
        /// </summary>
        /// <param name="penUrl">The full CodePen URL (e.g., "https://codepen.io/username/pen/abc123").</param>
        /// <returns>A tuple containing username and pen ID, or null if extraction fails.</returns>
        public (string? Username, string? PenId) ExtractPenInfo(string penUrl)
        {
            if (string.IsNullOrWhiteSpace(penUrl))
            {
                return (null, null);
            }

            var match = Regex.Match(penUrl, @"https?://codepen\.io/([^/]+)/pen/([^/?]+)");
            if (!match.Success)
            {
                return (null, null);
            }

            return (match.Groups[1].Value, match.Groups[2].Value);
        }

        /// <summary>
        /// Disposes the HttpClient instance.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes the resources used by the CodePenAgent.
        /// </summary>
        /// <param name="disposing">True if disposing managed resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _httpClient.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
