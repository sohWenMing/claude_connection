using Xunit;
using static ClaudeAPIBuilder.ClaudeAPIBuilder;

namespace ClaudeAPIBuilder.Tests
{
    public class ResponseParserTests
    {

        private const string SampleTextResponse = @"{
            ""id"": ""msg_01XFDUDYJgAACzvnptvVoYEL"",
            ""type"": ""message"",
            ""role"": ""assistant"",
            ""model"": ""claude-sonnet-4-5-20250929"",
            ""content"": [
                {""type"": ""text"", ""text"": ""Hello! How can I help you today?""}
            ],
            ""stop_reason"": ""end_turn"",
            ""usage"": {
                ""input_tokens"": 25,
                ""output_tokens"": 15
            }
        }";

        private const string SampleToolUseResponse = @"{
            ""id"": ""msg_02ABC"",
            ""type"": ""message"",
            ""role"": ""assistant"",
            ""model"": ""claude-sonnet-4-5-20250929"",
            ""content"": [
                {""type"": ""text"", ""text"": ""I'll look up the weather.""},
                {""type"": ""tool_use"", ""id"": ""toolu_abc123"", ""name"": ""get_weather"", ""input"": {""city"": ""Singapore""}},
                {""type"": ""tool_use"", ""id"": ""toolu_def456"", ""name"": ""get_time"", ""input"": {""timezone"": ""Asia/Singapore""}}
            ],
            ""stop_reason"": ""tool_use"",
            ""usage"": {
                ""input_tokens"": 100,
                ""output_tokens"": 50,
                ""cache_creation_input_tokens"": 10,
                ""cache_read_input_tokens"": 5
            }
        }";

        private const string SampleThinkingResponse = @"{
            ""id"": ""msg_03THK"",
            ""type"": ""message"",
            ""role"": ""assistant"",
            ""model"": ""claude-sonnet-4-5-20250929"",
            ""content"": [
                {""type"": ""thinking"", ""thinking"": ""Let me think about this step by step...""},
                {""type"": ""text"", ""text"": ""The answer is 42.""}
            ],
            ""stop_reason"": ""end_turn"",
            ""usage"": {
                ""input_tokens"": 50,
                ""output_tokens"": 200
            }
        }";

        [Fact]
        [Trait("Category", "Unit")]
        public void GetResponseText_ExtractsTextContent()
        {
GetResponseText(SampleTextResponse, out string text);
            Assert.Equal("Hello! How can I help you today?", text);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetResponseText_ConcatenatesMultipleTextBlocks()
        {
GetResponseText(SampleToolUseResponse, out string text);
            Assert.Equal("I'll look up the weather.", text);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetStopReason_ReturnsEndTurn()
        {
GetStopReason(SampleTextResponse, out string reason);
            Assert.Equal("end_turn", reason);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetStopReason_ReturnsToolUse()
        {
GetStopReason(SampleToolUseResponse, out string reason);
            Assert.Equal("tool_use", reason);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetUsage_ExtractsBasicTokenCounts()
        {
GetUsage(SampleTextResponse, out int input, out int output, out int cacheCreate, out int cacheRead);
            Assert.Equal(25, input);
            Assert.Equal(15, output);
            Assert.Equal(0, cacheCreate);
            Assert.Equal(0, cacheRead);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetUsage_ExtractsCacheTokenCounts()
        {
GetUsage(SampleToolUseResponse, out int input, out int output, out int cacheCreate, out int cacheRead);
            Assert.Equal(100, input);
            Assert.Equal(50, output);
            Assert.Equal(10, cacheCreate);
            Assert.Equal(5, cacheRead);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void HasToolUse_ReturnsTrueWhenToolUsePresent()
        {
HasToolUse(SampleToolUseResponse, out bool result);
            Assert.True(result);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void HasToolUse_ReturnsFalseForTextOnly()
        {
HasToolUse(SampleTextResponse, out bool result);
            Assert.False(result);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetToolCallCount_ReturnsTwoForTwoToolCalls()
        {
GetToolCallCount(SampleToolUseResponse, out int count);
            Assert.Equal(2, count);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetToolCallCount_ReturnsZeroForNoToolCalls()
        {
GetToolCallCount(SampleTextResponse, out int count);
            Assert.Equal(0, count);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetToolCall_ExtractsFirstToolCall()
        {
GetToolCall(SampleToolUseResponse, 0, out string id, out string name, out string inputJson);

            Assert.Equal("toolu_abc123", id);
            Assert.Equal("get_weather", name);
            Assert.Contains("Singapore", inputJson);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetToolCall_ExtractsSecondToolCall()
        {
GetToolCall(SampleToolUseResponse, 1, out string id, out string name, out string inputJson);

            Assert.Equal("toolu_def456", id);
            Assert.Equal("get_time", name);
            Assert.Contains("Asia/Singapore", inputJson);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetThinkingText_ExtractsThinkingContent()
        {
GetThinkingText(SampleThinkingResponse, out string text);
            Assert.Equal("Let me think about this step by step...", text);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetThinkingText_ReturnsEmptyWhenNoThinking()
        {
GetThinkingText(SampleTextResponse, out string text);
            Assert.Equal("", text);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetModel_ReturnsModelString()
        {
GetModel(SampleTextResponse, out string model);
            Assert.Equal("claude-sonnet-4-5-20250929", model);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetResponseId_ReturnsMessageId()
        {
GetResponseId(SampleTextResponse, out string id);
            Assert.Equal("msg_01XFDUDYJgAACzvnptvVoYEL", id);
        }
    }
}
