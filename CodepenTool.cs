using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Web;

namespace CodepenTools.Tools
{
    /// <summary>
    /// Input parameters for creating a CodePen pen.
    /// </summary>
    public class CodepenToolInput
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
    }

    /// <summary>
    /// Result from executing the CodePen tool.
    /// </summary>
    public class CodepenToolResult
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
        /// The generated CodePen prefill URL (available on success).
        /// </summary>
        [JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// The data object sent to CodePen (available on success).
        /// </summary>
        [JsonPropertyName("data")]
        public Dictionary<string, string>? Data { get; set; }

        /// <summary>
        /// The editors configuration (available on success).
        /// </summary>
        [JsonPropertyName("editors")]
        public string? Editors { get; set; }
    }

    /// <summary>
    /// Tool for creating CodePen pens using the CodePen prefill API.
    /// Generates a URL that can be used to fork or view the pen.
    /// </summary>
    public class CodepenTool
    {
        private const string CodepenPrefillBaseUrl = "https://codepen.io/pen/define/";

        /// <summary>
        /// Gets the description of this tool.
        /// </summary>
        public string Description => "Create a CodePen pen using the CodePen prefill API. Generates a URL that can be used to fork or view the pen.";

        /// <summary>
        /// Executes the CodePen tool with the provided input.
        /// </summary>
        /// <param name="input">The input parameters for creating the CodePen.</param>
        /// <returns>A result object containing the outcome of the operation.</returns>
        public CodepenToolResult Execute(CodepenToolInput input)
        {
            return ExecuteAsync(input).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously executes the CodePen tool with the provided input.
        /// </summary>
        /// <param name="input">The input parameters for creating the CodePen.</param>
        /// <returns>A result object containing the outcome of the operation.</returns>
        public async System.Threading.Tasks.Task<CodepenToolResult> ExecuteAsync(CodepenToolInput input)
        {
            // Defensive check: At least one content type should be provided
            if (string.IsNullOrWhiteSpace(input.Html) && 
                string.IsNullOrWhiteSpace(input.Css) && 
                string.IsNullOrWhiteSpace(input.Js))
            {
                return new CodepenToolResult
                {
                    Success = false,
                    Error = "No content provided",
                    Message = "At least one of html, css, or js must be provided."
                };
            }

            // Validate editors parameter (should be 3 digits of 0s and 1s)
            if (string.IsNullOrWhiteSpace(input.Editors) || 
                input.Editors.Length != 3 || 
                !RegexUtilities.IsMatch(input.Editors, "^[01]{3}$"))
            {
                return new CodepenToolResult
                {
                    Success = false,
                    Error = "Invalid editors parameter",
                    Message = "The \"editors\" parameter must be a 3-digit string of 0s and 1s (e.g., \"101\", \"111\", \"010\")."
                };
            }

            try
            {
                // Build the data object for the prefill API
                // According to CodePen documentation, all options should be in the data JSON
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

                // Include editors in the data object as per CodePen documentation
                data["editors"] = input.Editors;

                // URL-encode the data parameter
                var options = new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                string jsonData = JsonSerializer.Serialize(data, options);
                string dataParam = Uri.EscapeDataString(jsonData);

                // Build the prefill URL using the correct CodePen endpoint
                // According to CodePen documentation, the endpoint is /pen/define/
                string prefillUrl = $"{CodepenPrefillBaseUrl}?data={dataParam}";

                return new CodepenToolResult
                {
                    Success = true,
                    Message = "CodePen prefill URL generated successfully",
                    Url = prefillUrl,
                    Data = data,
                    Editors = input.Editors
                };
            }
            catch (Exception ex)
            {
                return new CodepenToolResult
                {
                    Success = false,
                    Error = "Failed to generate CodePen URL",
                    Message = ex.Message
                };
            }
        }
    }

    /// <summary>
    /// Utility class for regular expression operations.
    /// </summary>
    internal static class RegexUtilities
    {
        /// <summary>
        /// Checks if the input string matches the specified pattern.
        /// </summary>
        /// <param name="input">The input string to test.</param>
        /// <param name="pattern">The regular expression pattern.</param>
        /// <returns>True if the input matches the pattern; otherwise, false.</returns>
        public static bool IsMatch(string input, string pattern)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(input, pattern);
        }
    }
}
