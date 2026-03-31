using Newtonsoft.Json.Linq;
using Xunit;
using static ClaudeAPIBuilder.ClaudeAPIBuilder;

namespace ClaudeAPIBuilder.Tests
{
    public class RequestBuilderTests
    {

        [Fact]
        [Trait("Category", "Unit")]
        public void NewRequest_CreatesBaseRequestWithModelAndMaxTokens()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);

            var obj = JObject.Parse(json);
            Assert.Equal("claude-sonnet-4-5", (string)obj["model"]);
            Assert.Equal(4096, (int)obj["max_tokens"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetSystemPrompt_SetsSystemField()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetSystemPrompt(json, "You are helpful.", out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal("You are helpful.", (string)obj["system"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetSystemPrompt_OverwritesPreviousValue()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetSystemPrompt(json, "First prompt", out string first);
SetSystemPrompt(first, "Second prompt", out string second);

            var obj = JObject.Parse(second);
            Assert.Equal("Second prompt", (string)obj["system"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetTemperature_SetsTemperatureField()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetTemperature(json, 0.7m, out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal(0.7m, (decimal)obj["temperature"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetTopP_SetsTopPField()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetTopP(json, 0.9m, out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal(0.9m, (decimal)obj["top_p"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetTopK_SetsTopKField()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetTopK(json, 50, out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal(50, (int)obj["top_k"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddStopSequence_CreatesArrayAndAddsSequence()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
AddStopSequence(json, "END", out string updated);

            var obj = JObject.Parse(updated);
            var arr = (JArray)obj["stop_sequences"];
            Assert.Single(arr);
            Assert.Equal("END", (string)arr[0]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddStopSequence_AppendsMultipleSequences()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
AddStopSequence(json, "END", out string first);
AddStopSequence(first, "STOP", out string second);

            var obj = JObject.Parse(second);
            var arr = (JArray)obj["stop_sequences"];
            Assert.Equal(2, arr.Count);
            Assert.Equal("END", (string)arr[0]);
            Assert.Equal("STOP", (string)arr[1]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void EnableThinking_SetsThinkingObject()
        {
NewRequest("claude-sonnet-4-5", 16384, out string json);
EnableThinking(json, 10000, out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal("enabled", (string)obj["thinking"]["type"]);
            Assert.Equal(10000, (int)obj["thinking"]["budget_tokens"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void DisableThinking_RemovesThinkingObject()
        {
NewRequest("claude-sonnet-4-5", 16384, out string json);
EnableThinking(json, 10000, out string enabled);
DisableThinking(enabled, out string disabled);

            var obj = JObject.Parse(disabled);
            Assert.Null(obj["thinking"]);
        }
    }
}
