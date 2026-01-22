using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using CodePenAgentFramework;

namespace CodePenAgentTests
{
    /// <summary>
    /// Comprehensive unit tests for CodePenAgent class.
    /// Tests cover the new CodePenResult-based API with proper assertions.
    /// </summary>
    public class CodePenAgentTests
    {
        private readonly CodePenAgent _agent;

        public CodePenAgentTests()
        {
            _agent = new CodePenAgent();
        }

        #region CreatePenAsync Tests

        [Fact]
        public async Task CreatePenAsync_WithValidInput_ReturnsSuccess()
        {
            // Arrange
            var input = new CreatePenInput
            {
                Html = "<div>Hello World</div>",
                Css = "body { color: red; }",
                Js = "console.log('test');",
                Editors = "111",
                Title = "Test Pen",
                Description = "A test pen"
            };

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("CodePen prefill URL generated successfully", result.Message);
            Assert.NotNull(result.Url);
            Assert.StartsWith("https://codepen.io/pen/define/?", result.Url);
            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task CreatePenAsync_WithMinimalInput_ReturnsSuccess()
        {
            // Arrange
            var input = new CreatePenInput
            {
                Html = "<div>Minimal</div>"
            };

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("CodePen prefill URL generated successfully", result.Message);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task CreatePenAsync_WithEmptyInput_ReturnsError()
        {
            // Arrange
            var input = new CreatePenInput();

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("No content provided", result.Error);
            Assert.Equal("At least one of html, css, or js must be provided.", result.Message);
        }

        [Fact]
        public async Task CreatePenAsync_WithNullInput_ReturnsErrorResult()
        {
            // Arrange
            CreatePenInput input = null!;

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            // Implementation returns error result instead of throwing exception
            Assert.False(result.Success);
            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task CreatePenAsync_WithEmptyHtml_ReturnsSuccess()
        {
            // Arrange
            var input = new CreatePenInput
            {
                Html = string.Empty,
                Css = "body { margin: 0; }",
                Js = "console.log('test');"
            };

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task CreatePenAsync_WithLargeContent_ReturnsSuccess()
        {
            // Arrange
            var largeHtml = new string('a', 100000);
            var largeCss = new string('b', 100000);
            var largeJs = new string('c', 100000);
            
            var input = new CreatePenInput
            {
                Html = largeHtml,
                Css = largeCss,
                Js = largeJs
            };

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task CreatePenAsync_WithSpecialCharacters_ReturnsSuccess()
        {
            // Arrange
            var input = new CreatePenInput
            {
                Html = "<div><script>alert('test');</script></div>",
                Css = "body::before { content: '© 2024'; }",
                Js = "const str = 'Hello \"world\"';"
            };

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task CreatePenAsync_WithInvalidEditors_ReturnsError()
        {
            // Arrange
            var input = new CreatePenInput
            {
                Html = "<div>Test</div>",
                Editors = "invalid"
            };

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid editors parameter", result.Error);
            Assert.Contains("editors", result.Message);
        }

        [Fact]
        public async Task CreatePenAsync_WithPreprocessors_ReturnsSuccess()
        {
            // Arrange
            var input = new CreatePenInput
            {
                Html = "<div>Test</div>",
                Css = "$primary: #3498db;\nbody { background: $primary; }",
                Js = "import { hello } from './utils.js';\nhello();",
                Editors = "111",
                CssPreProcessor = "scss",
                HtmlPreProcessor = "none",
                JsPreProcessor = "babel",
                CssExternal = "https://example.com/style.css",
                JsExternal = "https://example.com/script.js",
                Tags = "scss,babel,advanced"
            };

            // Act
            var result = await _agent.CreatePenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region EmbedPen Tests

        [Fact]
        public void EmbedPen_WithValidInput_ReturnsSuccess()
        {
            // Arrange
            var input = new EmbedPenInput
            {
                PenId = "abc123",
                Username = "testuser",
                Height = 400,
                DefaultTab = "result",
                Editable = false,
                Preview = true,
                ClickToLoad = false,
                ThemeId = "dark",
                Title = "Test Embed",
                Description = "Test embed description"
            };

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("CodePen embed HTML generated successfully", result.Message);
            Assert.NotNull(result.Url);
            Assert.NotNull(result.Data);
            
            if (result.Data is Dictionary<string, object> data)
            {
                Assert.True(data.ContainsKey("embedHtml"));
                Assert.True(data.ContainsKey("scriptEmbedHtml"));
                Assert.True(data.ContainsKey("penUrl"));
            }
        }

        [Fact]
        public void EmbedPen_WithMinimalInput_ReturnsSuccess()
        {
            // Arrange
            var input = new EmbedPenInput
            {
                PenId = "abc123",
                Username = "testuser"
            };

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public void EmbedPen_WithEmptyPenId_ReturnsError()
        {
            // Arrange
            var input = new EmbedPenInput();

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid penId", result.Error);
            Assert.Equal("A valid penId is required.", result.Message);
        }

        [Fact]
        public void EmbedPen_WithNullInput_ReturnsErrorResult()
        {
            // Arrange
            EmbedPenInput input = null!;

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            // Implementation returns error result instead of throwing exception
            Assert.False(result.Success);
            Assert.NotNull(result.Error);
        }

        [Fact]
        public void EmbedPen_WithCustomHeight_ReturnsSuccess()
        {
            // Arrange
            var input = new EmbedPenInput
            {
                PenId = "test123",
                Username = "user",
                Height = 600
            };

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.True(result.Success);
        }

        [Fact]
        public void EmbedPen_WithEditableTrue_ReturnsSuccess()
        {
            // Arrange
            var input = new EmbedPenInput
            {
                PenId = "test123",
                Username = "user",
                Editable = true
            };

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.True(result.Success);
        }

        [Fact]
        public void EmbedPen_WithClickToLoadTrue_ReturnsSuccess()
        {
            // Arrange
            var input = new EmbedPenInput
            {
                PenId = "test123",
                Username = "user",
                ClickToLoad = true
            };

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.True(result.Success);
        }

        [Fact]
        public void EmbedPen_WithDifferentDefaultTabs_ReturnsSuccess()
        {
            // Arrange
            var tabs = new[] { "html", "css", "js", "result" };
            
            foreach (var tab in tabs)
            {
                var input = new EmbedPenInput
                {
                    PenId = "test123",
                    Username = "user",
                    DefaultTab = tab
                };

                // Act
                var result = _agent.EmbedPen(input);

                // Assert
                Assert.True(result.Success);
            }
        }

        [Fact]
        public void EmbedPen_WithDifferentThemes_ReturnsSuccess()
        {
            // Arrange
            var themes = new[] { "light", "dark", "0", "1", "2", "3" };
            
            foreach (var theme in themes)
            {
                var input = new EmbedPenInput
                {
                    PenId = "test123",
                    Username = "user",
                    ThemeId = theme
                };

                // Act
                var result = _agent.EmbedPen(input);

                // Assert
                Assert.True(result.Success);
            }
        }

        [Fact]
        public void EmbedPen_WithAllParameters_ReturnsSuccess()
        {
            // Arrange
            var input = new EmbedPenInput
            {
                PenId = "test123",
                Username = "user",
                Height = 500,
                DefaultTab = "css",
                Editable = true,
                Preview = false,
                ClickToLoad = true,
                ThemeId = "dark"
            };

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
        }

        #endregion

        #region OEmbedPenAsync Tests

        [Fact]
        public async Task OEmbedPenAsync_WithValidInput_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Format = "json",
                Fetch = false,
                Callback = "callbackFunction"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("OEmbed URL generated successfully", result.Message);
            Assert.NotNull(result.Url);
            Assert.StartsWith("https://codepen.io/api/oembed", result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithMinimalInput_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithEmptyPenUrl_ReturnsError()
        {
            // Arrange
            var input = new OEmbedPenInput();

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid penUrl", result.Error);
            Assert.Equal("A valid penUrl is required.", result.Message);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithNullInput_ReturnsErrorResult()
        {
            // Arrange
            OEmbedPenInput input = null!;

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            // Implementation returns error result instead of throwing exception
            Assert.False(result.Success);
            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithJsonFormat_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Format = "json"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("format=json", result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithJsFormat_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Format = "js",
                Callback = "myCallback"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("format=js", result.Url);
            Assert.Contains("callback=myCallback", result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithFetchTrue_ReturnsUrlGenerated()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Fetch = true
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            // Fetch=true makes actual HTTP request which may fail
            // Just verify URL is generated
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithFetchFalse_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Fetch = false
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithCallback_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Callback = "myCallback"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("callback=myCallback", result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithInvalidUrl_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "not-a-valid-url"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            // Implementation only checks if URL is not empty, doesn't validate format
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithFullPenUrl_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithDetailsUrl_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/details/abc123"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithFullUrl_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/full/abc123"
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task OEmbedPenAsync_WithCustomHeight_ReturnsSuccess()
        {
            // Arrange
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                Height = 400
            };

            // Act
            var result = await _agent.OEmbedPenAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("height=400", result.Url);
        }

        #endregion

        #region UrlExtensionsAsync Tests

        [Fact]
        public async Task UrlExtensionsAsync_WithValidInput_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "code",
                CodeType = "html",
                ScreenshotSize = "large",
                Layout = "top",
                Editors = "0011"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithMinimalInput_ReturnsError()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "invalid"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid extensionType", result.Error);
            Assert.Contains("must be one of", result.Message);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithEmptyInput_ReturnsError()
        {
            // Arrange
            var input = new UrlExtensionsInput();

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid penUrl", result.Error);
            Assert.Equal("A valid penUrl is required.", result.Message);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithNullInput_ReturnsErrorResult()
        {
            // Arrange
            UrlExtensionsInput input = null!;

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            // Implementation returns error result instead of throwing exception
            Assert.False(result.Success);
            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithCodeExtension_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "code",
                CodeType = "html"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.EndsWith(".html", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithCssCodeType_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "code",
                CodeType = "css"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.EndsWith(".css", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithJsCodeType_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "code",
                CodeType = "js"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.EndsWith(".js", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithSmallScreenshot_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "screenshot",
                ScreenshotSize = "small"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.EndsWith("/image/small.png", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithLargeScreenshot_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "screenshot",
                ScreenshotSize = "large"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.EndsWith("/image/large.png", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithTopLayout_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Layout = "top"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("layout=top", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithLeftLayout_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Layout = "left"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("layout=left", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithRightLayout_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Layout = "right"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("layout=right", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithEditors001_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Editors = "0010"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("editors=0010", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithEditors010_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Editors = "0100"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("editors=0100", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithEditors100_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Editors = "1000"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("editors=1000", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithEditors111_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Editors = "1111"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.Contains("editors=1111", result.Url);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithAllParameters_ReturnsSuccess()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                CodeType = "html",
                ScreenshotSize = "large",
                Layout = "top",
                Editors = "1010"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithMissingCodeType_ReturnsError()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "code"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Missing codeType", result.Error);
            Assert.Contains("codeType is required", result.Message);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithMissingScreenshotSize_ReturnsError()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "screenshot"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Missing screenshotSize", result.Error);
            Assert.Contains("screenshotSize is required", result.Message);
        }

        [Fact]
        public async Task UrlExtensionsAsync_WithInvalidEditorsFormat_ReturnsError()
        {
            // Arrange
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/username/pen/abc123",
                ExtensionType = "editor",
                Editors = "invalid"
            };

            // Act
            var result = await _agent.UrlExtensionsAsync(input);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid editors parameter", result.Error);
            Assert.Contains("4-digit string of 0s and 1s", result.Message);
        }

        #endregion

        #region Edge Cases and Integration Tests

        [Fact]
        public async Task AllMethods_HandleNullGracefully_ReturnErrorResults()
        {
            // Arrange
            CreatePenInput nullCreateInput = null!;
            EmbedPenInput nullEmbedInput = null!;
            UrlExtensionsInput nullUrlExtensionInput = null!;

            // Act
            var createResult = await _agent.CreatePenAsync(nullCreateInput);
            var embedResult = _agent.EmbedPen(nullEmbedInput);
            var urlExtensionResult = await _agent.UrlExtensionsAsync(nullUrlExtensionInput);

            // Assert
            Assert.False(createResult.Success);
            Assert.NotNull(createResult.Error);
            
            Assert.False(embedResult.Success);
            Assert.NotNull(embedResult.Error);
            
            Assert.False(urlExtensionResult.Success);
            Assert.NotNull(urlExtensionResult.Error);
        }

        [Fact]
        public async Task AllMethods_HandleEmptyObjects_ReturnAppropriateResults()
        {
            // Arrange
            var emptyCreateInput = new CreatePenInput();
            var emptyEmbedInput = new EmbedPenInput();
            var emptyOEmbedInput = new OEmbedPenInput();
            var emptyUrlExtensionInput = new UrlExtensionsInput();

            // Act
            var createResult = await _agent.CreatePenAsync(emptyCreateInput);
            var embedResult = _agent.EmbedPen(emptyEmbedInput);
            var oEmbedResult = await _agent.OEmbedPenAsync(emptyOEmbedInput);
            var urlExtensionResult = await _agent.UrlExtensionsAsync(emptyUrlExtensionInput);

            // Assert
            Assert.False(createResult.Success);
            Assert.Equal("No content provided", createResult.Error);
            Assert.Equal("At least one of html, css, or js must be provided.", createResult.Message);
            
            Assert.False(embedResult.Success);
            Assert.Equal("Invalid penId", embedResult.Error);
            
            Assert.False(oEmbedResult.Success);
            Assert.Equal("Invalid penUrl", oEmbedResult.Error);
            
            Assert.False(urlExtensionResult.Success);
            Assert.Equal("Invalid penUrl", urlExtensionResult.Error);
        }

        [Fact]
        public void EmbedPen_SyncMethod_WorksCorrectly()
        {
            // Arrange
            var input = new EmbedPenInput
            {
                PenId = "test123",
                Username = "user"
            };

            // Act
            var result = _agent.EmbedPen(input);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Url);
        }

        [Fact]
        public async Task AsyncMethods_CompleteSuccessfully()
        {
            // Arrange
            var createInput = new CreatePenInput { Html = "<div>Test</div>" };
            var oEmbedInput = new OEmbedPenInput { PenUrl = "https://codepen.io/user/pen/test123" };
            var urlExtensionInput = new UrlExtensionsInput { PenUrl = "https://codepen.io/user/pen/test123", ExtensionType = "code", CodeType = "html" };

            // Act
            var createTask = _agent.CreatePenAsync(createInput);
            var oEmbedTask = _agent.OEmbedPenAsync(oEmbedInput);
            var urlExtensionTask = _agent.UrlExtensionsAsync(urlExtensionInput);

            var createResult = await createTask;
            var oEmbedResult = await oEmbedTask;
            var urlExtensionResult = await urlExtensionTask;

            await Task.WhenAll(createTask, oEmbedTask, urlExtensionTask);

            // Assert
            Assert.True(createResult.Success);
            Assert.True(oEmbedResult.Success);
            Assert.True(urlExtensionResult.Success);
        }

        #endregion

        #region Input Model Validation Tests

        [Fact]
        public void CreatePenInput_AllPropertiesAreSettable()
        {
            // Arrange & Act
            var input = new CreatePenInput
            {
                Html = "<div>Test</div>",
                Css = "body { color: red; }",
                Js = "console.log('test');",
                Editors = "001",
                Title = "Test Title",
                Description = "Test Description",
                CssPreProcessor = "scss",
                HtmlPreProcessor = "pug",
                JsPreProcessor = "babel",
                CssExternal = "https://example.com/style.css",
                JsExternal = "https://example.com/script.js",
                Tags = "scss,babel,advanced"
            };

            // Assert
            Assert.Equal("<div>Test</div>", input.Html);
            Assert.Equal("body { color: red; }", input.Css);
            Assert.Equal("console.log('test');", input.Js);
            Assert.Equal("001", input.Editors);
            Assert.Equal("Test Title", input.Title);
            Assert.Equal("Test Description", input.Description);
            Assert.Equal("scss", input.CssPreProcessor);
            Assert.Equal("pug", input.HtmlPreProcessor);
            Assert.Equal("babel", input.JsPreProcessor);
            Assert.Equal("https://example.com/style.css", input.CssExternal);
            Assert.Equal("https://example.com/script.js", input.JsExternal);
            Assert.Equal("scss,babel,advanced", input.Tags);
        }

        [Fact]
        public void EmbedPenInput_AllPropertiesAreSettable()
        {
            // Arrange & Act
            var input = new EmbedPenInput
            {
                PenId = "test123",
                Username = "testuser"
            };

            // Assert
            Assert.Equal(300, input.Height);
            Assert.Equal("result", input.DefaultTab);
            Assert.False(input.Editable);
            Assert.False(input.Preview);
            Assert.False(input.ClickToLoad);
        }

        [Fact]
        public void OEmbedPenInput_DefaultFormatIsJson()
        {
            // Arrange & Act
            var input = new OEmbedPenInput();

            // Assert
            Assert.Equal("json", input.Format);
            Assert.False(input.Fetch);
        }

        [Fact]
        public void OEmbedPenInput_AllPropertiesAreSettable()
        {
            // Arrange & Act
            var input = new OEmbedPenInput
            {
                PenUrl = "https://codepen.io/user/pen/abc123",
                Format = "xml",
                Fetch = true,
                Callback = "callbackFunction",
                Height = 400
            };

            // Assert
            Assert.Equal("https://codepen.io/user/pen/abc123", input.PenUrl);
            Assert.Equal("xml", input.Format);
            Assert.True(input.Fetch);
            Assert.Equal("callbackFunction", input.Callback);
            Assert.Equal(400, input.Height);
        }

        [Fact]
        public void UrlExtensionsInput_AllPropertiesAreSettable()
        {
            // Arrange & Act
            var input = new UrlExtensionsInput
            {
                PenUrl = "https://codepen.io/user/pen/abc123",
                ExtensionType = "details",
                CodeType = "html",
                ScreenshotSize = "large",
                Layout = "top",
                Editors = "1010"
            };

            // Assert
            Assert.Equal("https://codepen.io/user/pen/abc123", input.PenUrl);
            Assert.Equal("details", input.ExtensionType);
            Assert.Equal("html", input.CodeType);
            Assert.Equal("large", input.ScreenshotSize);
            Assert.Equal("top", input.Layout);
            Assert.Equal("1010", input.Editors);
        }

        #endregion

        #region Concurrency Tests

        [Fact]
        public async Task MultipleConcurrentCalls_HandleCorrectly()
        {
            // Arrange
            var createInput = new CreatePenInput { Html = "<div>Test</div>" };
            var embedInput = new EmbedPenInput { PenId = "test123", Username = "user" };
            var oEmbedInput = new OEmbedPenInput { PenUrl = "https://codepen.io/user/pen/test123" };
            var urlExtensionInput = new UrlExtensionsInput { PenUrl = "https://codepen.io/user/pen/test123", ExtensionType = "code", CodeType = "html" };

            // Act
            var tasks = new List<Task<CodePenResult>>();
            for (int i = 0; i < 10; i++)
            {
                tasks.Add(_agent.CreatePenAsync(createInput));
                tasks.Add(_agent.OEmbedPenAsync(oEmbedInput));
                tasks.Add(_agent.UrlExtensionsAsync(urlExtensionInput));
            }

            var results = new List<CodePenResult>();
            foreach (var task in tasks)
            {
                results.Add(await task);
            }

            // Assert
            Assert.Equal(30, results.Count);
            Assert.All(results, result => Assert.True(result.Success));
        }

        #endregion
    }
}
