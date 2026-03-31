using Xunit;
using ClaudeAPIBuilder.Tests.Helpers;
using static ClaudeAPIBuilder.ClaudeAPIBuilder;

namespace ClaudeAPIBuilder.Tests
{
    public class IntegrationTests : IClassFixture<TestFixture>
    {
        private const string Model = "claude-sonnet-4-20250514";
        private const string BaseURL = "https://api.anthropic.com/v1/messages";
        private const int MaxTokens = 1024;

        private readonly TestFixture _fixture;

        public IntegrationTests(TestFixture fixture)
        {
            _fixture = fixture;
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void SimpleChat_ReturnsNonEmptyResponseWith200()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

NewRequest(Model, MaxTokens, out string request);
SetSystemPrompt(request, "You are a helpful assistant. Reply in one sentence.", out request);
AddUserMessage(request, "What is 2 + 2?", out request);

CallClaudeAPI(request, _fixture.ApiKey, BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.Equal(200, statusCode);
            Assert.True(string.IsNullOrEmpty(errorMessage), $"Unexpected error: {errorMessage}");

GetResponseText(responseJSON, out string responseText);
            Assert.False(string.IsNullOrWhiteSpace(responseText), "Response text should not be empty");
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void MultiTurn_ClaudeRemembersContext()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

NewRequest(Model, MaxTokens, out string request);
SetSystemPrompt(request,
                "You are a helpful assistant. Answer concisely in one sentence.", out request);

AddUserMessage(request, "My name is TestUser42.", out request);
AddAssistantMessage(request, "Nice to meet you, TestUser42!", out request);
AddUserMessage(request, "What is my name?", out request);

CallClaudeAPI(request, _fixture.ApiKey, BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.Equal(200, statusCode);
            Assert.True(string.IsNullOrEmpty(errorMessage), $"Unexpected error: {errorMessage}");

GetResponseText(responseJSON, out string responseText);
            Assert.Contains("TestUser42", responseText);
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void ToolUseLoop_ExecutesToolAndReturnsFinalText()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

NewRequest(Model, MaxTokens, out string request);
SetSystemPrompt(request,
                "You are a weather assistant. Use the get_weather tool to answer weather questions.", out request);
AddUserMessage(request, "What is the weather in Singapore?", out request);

NewSchema(out string schema);
BuildSchemaProperty(schema, "city", "string", "The city name", true, out schema);

AddTool(request, "get_weather",
                "Get the current weather for a given city",
                schema, out request);
SetToolChoice(request, "any", "", out request);

CallClaudeAPI(request, _fixture.ApiKey, BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.Equal(200, statusCode);

HasToolUse(responseJSON, out bool hasToolUse);
            Assert.True(hasToolUse, "Claude should respond with a tool_use block");

GetToolCallCount(responseJSON, out int toolCount);
            Assert.True(toolCount >= 1, "Should have at least one tool call");

GetToolCall(responseJSON, 0,
                out string toolCallId, out string toolName, out string inputJSON);
            Assert.Equal("get_weather", toolName);
            Assert.False(string.IsNullOrEmpty(toolCallId));

AddAssistantRawResponse(request, responseJSON, out request);
AddToolResult(request, toolCallId,
                "32°C, sunny, humidity 75%", false, out request);

SetToolChoice(request, "auto", "", out request);

CallClaudeAPI(request, _fixture.ApiKey, BaseURL,
                out string finalResponseJSON, out int finalStatusCode, out string finalError);

            Assert.Equal(200, finalStatusCode);

GetResponseText(finalResponseJSON, out string finalText);
            Assert.False(string.IsNullOrWhiteSpace(finalText), "Final response should contain text");
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void ThinkingMode_ReturnsThinkingText()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

NewRequest(Model, 16384, out string request);
EnableThinking(request, 2048, out request);
AddUserMessage(request,
                "Is 97 a prime number? Explain your reasoning step by step.", out request);

CallClaudeAPI(request, _fixture.ApiKey, BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.Equal(200, statusCode);
            Assert.True(string.IsNullOrEmpty(errorMessage), $"Unexpected error: {errorMessage}");

GetThinkingText(responseJSON, out string thinkingText);
            Assert.False(string.IsNullOrWhiteSpace(thinkingText),
                "Thinking text should be non-empty when extended thinking is enabled");

GetResponseText(responseJSON, out string responseText);
            Assert.False(string.IsNullOrWhiteSpace(responseText),
                "Response text should also be non-empty");
        }

        [SkippableFact]
        [Trait("Category", "Integration")]
        public void ErrorHandling_EmptyApiKeyReturnsError()
        {
            Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

NewRequest(Model, MaxTokens, out string request);
AddUserMessage(request, "Hello", out request);

CallClaudeAPI(request, "", BaseURL,
                out string responseJSON, out int statusCode, out string errorMessage);

            Assert.NotEqual(200, statusCode);
            Assert.False(string.IsNullOrEmpty(errorMessage),
                "Error message should be populated for invalid API key");
        }
    }
}
