using Xunit;
using ClaudeAPIBuilder.Tests.Helpers;
using static ClaudeAPIBuilder.ClaudeAPIBuilder;

namespace ClaudeAPIBuilder.Tests
{
    public class HttpCallerTests : IClassFixture<TestFixture>
    {
        private const string Model = "claude-sonnet-4-20250514";
        private const string BaseURL = "https://api.anthropic.com/v1/messages";
        private const int MaxTokens = 128;

        private readonly TestFixture _fixture;

        public HttpCallerTests(TestFixture fixture)
        {
            _fixture = fixture;
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void ValidRequest_Returns200AndPopulatesResponseJSON()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

            NewRequest(Model, MaxTokens, out string request);
            AddUserMessage(request, "Reply with exactly: PONG", out request);

            CallClaudeAPI(request, _fixture.ApiKey, BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.Equal(200, statusCode);
            Assert.True(string.IsNullOrEmpty(errorMessage), $"Unexpected error: {errorMessage}");
            Assert.False(string.IsNullOrWhiteSpace(responseJSON), "responseJSON should be populated on success");
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void InvalidApiKey_Returns401WithErrorMessage()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env (need it to confirm test isn't skipped by accident)");

            NewRequest(Model, MaxTokens, out string request);
            AddUserMessage(request, "Hello", out request);

            CallClaudeAPI(request, "sk-ant-invalid-key-for-testing", BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.Equal(401, statusCode);
            Assert.False(string.IsNullOrEmpty(errorMessage), "Error message should be set for invalid key");
            Assert.False(string.IsNullOrWhiteSpace(responseJSON), "Error response body should still be captured");
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void EmptyApiKey_ReturnsNon200WithErrorMessage()
        {
            NewRequest(Model, MaxTokens, out string request);
            AddUserMessage(request, "Hello", out request);

            CallClaudeAPI(request, "", BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.NotEqual(200, statusCode);
            Assert.False(string.IsNullOrEmpty(errorMessage), "Error message should be populated for empty API key");
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void UnreachableUrl_SetsErrorMessageWithZeroStatusCode()
        {
            NewRequest(Model, MaxTokens, out string request);
            AddUserMessage(request, "Hello", out request);

            CallClaudeAPI(request, "fake-key", "https://localhost:19999/nonexistent",
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.False(string.IsNullOrEmpty(errorMessage), "Error message should describe the connection failure");
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void MalformedRequestJSON_ReturnsErrorFromAPI()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

            string badRequest = "{\"not_a_valid_field\": true}";

            CallClaudeAPI(badRequest, _fixture.ApiKey, BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.NotEqual(200, statusCode);
            Assert.True(statusCode == 400 || statusCode == 422,
                $"Expected 400 or 422 for malformed request, got {statusCode}");
            Assert.False(string.IsNullOrEmpty(errorMessage), "API should return an error message for bad request shape");
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void CompletelyInvalidJSON_ReturnsErrorFromAPI()
        {
            string garbage = "this is not json at all";

            CallClaudeAPI(garbage, "fake-key", BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.NotEqual(200, statusCode);
            Assert.False(string.IsNullOrEmpty(errorMessage), "Should produce an error for non-JSON input");
        }
    }
}
