using Newtonsoft.Json.Linq;
using Xunit;
using static ClaudeAPIBuilder.ClaudeAPIBuilder;

namespace ClaudeAPIBuilder.Tests
{
    public class ToolBuilderTests
    {

        private string CreateRequestWithMessage()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
AddUserMessage(json, "Hello", out string updated);
            return updated;
        }

        private string CreateToolSchema()
        {
NewSchema(out string schema);
BuildSchemaProperty(schema, "city", "string", "City name", true, out string updated);
            return updated;
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddTool_RegistersToolWithSchema()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
            var schema = CreateToolSchema();
AddTool(json, "get_weather", "Get weather for a city", schema, out string updated);

            var obj = JObject.Parse(updated);
            var tools = (JArray)obj["tools"];
            Assert.Single(tools);
            Assert.Equal("get_weather", (string)tools[0]["name"]);
            Assert.Equal("Get weather for a city", (string)tools[0]["description"]);
            Assert.Equal("object", (string)tools[0]["input_schema"]["type"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddTool_MultipleTools_AppendsToArray()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
            var schema = CreateToolSchema();
AddTool(json, "get_weather", "Get weather", schema, out string step1);
AddTool(step1, "get_time", "Get time", schema, out string step2);

            var obj = JObject.Parse(step2);
            Assert.Equal(2, ((JArray)obj["tools"]).Count);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetToolChoice_Auto_SetsAutoType()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetToolChoice(json, "auto", "", out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal("auto", (string)obj["tool_choice"]["type"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetToolChoice_Any_SetsAnyType()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetToolChoice(json, "any", "", out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal("any", (string)obj["tool_choice"]["type"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetToolChoice_Tool_SetsTypeAndName()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetToolChoice(json, "tool", "get_weather", out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal("tool", (string)obj["tool_choice"]["type"]);
            Assert.Equal("get_weather", (string)obj["tool_choice"]["name"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SetToolChoice_None_SetsNoneType()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
SetToolChoice(json, "none", "", out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal("none", (string)obj["tool_choice"]["type"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddAssistantRawResponse_AddsAssistantMessageWithContent()
        {
            var json = CreateRequestWithMessage();

            var rawResponse = @"{
                ""id"": ""msg_123"",
                ""type"": ""message"",
                ""role"": ""assistant"",
                ""content"": [
                    {""type"": ""text"", ""text"": ""Let me look that up.""},
                    {""type"": ""tool_use"", ""id"": ""toolu_abc"", ""name"": ""get_weather"", ""input"": {""city"": ""Singapore""}}
                ],
                ""stop_reason"": ""tool_use""
            }";

AddAssistantRawResponse(json, rawResponse, out string updated);

            var obj = JObject.Parse(updated);
            var messages = (JArray)obj["messages"];
            Assert.Equal(2, messages.Count);

            var assistantMsg = messages[1];
            Assert.Equal("assistant", (string)assistantMsg["role"]);
            var content = (JArray)assistantMsg["content"];
            Assert.Equal(2, content.Count);
            Assert.Equal("text", (string)content[0]["type"]);
            Assert.Equal("tool_use", (string)content[1]["type"]);
            Assert.Equal("toolu_abc", (string)content[1]["id"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddToolResult_AddsToolResultUserMessage()
        {
            var json = CreateRequestWithMessage();

AddToolResult(json, "toolu_abc123", "32C sunny", false, out string updated);

            var obj = JObject.Parse(updated);
            var messages = (JArray)obj["messages"];
            Assert.Equal(2, messages.Count);

            var toolResultMsg = messages[1];
            Assert.Equal("user", (string)toolResultMsg["role"]);
            var content = (JArray)toolResultMsg["content"];
            Assert.Single(content);
            Assert.Equal("tool_result", (string)content[0]["type"]);
            Assert.Equal("toolu_abc123", (string)content[0]["tool_use_id"]);
            Assert.Equal("32C sunny", (string)content[0]["content"]);
            Assert.False((bool)content[0]["is_error"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddToolResult_WithError_SetsIsErrorTrue()
        {
            var json = CreateRequestWithMessage();

AddToolResult(json, "toolu_err", "City not found", true, out string updated);

            var obj = JObject.Parse(updated);
            var content = (JArray)obj["messages"][1]["content"];
            Assert.True((bool)content[0]["is_error"]);
        }
    }
}
