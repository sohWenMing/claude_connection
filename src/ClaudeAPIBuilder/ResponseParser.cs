using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeAPIBuilder
{
    public partial class ClaudeAPIBuilder
    {
        public static void GetResponseText(string responseJSON, out string responseText)
        {
            var response = JObject.Parse(responseJSON);
            var content = (JArray)response["content"];

            var textBlocks = content
                .Where(b => (string)b["type"] == "text")
                .Select(b => (string)b["text"]);

            responseText = string.Join("", textBlocks);
        }

        public static void GetStopReason(string responseJSON, out string stopReason)
        {
            var response = JObject.Parse(responseJSON);
            stopReason = (string)response["stop_reason"] ?? "";
        }

        public static void GetUsage(string responseJSON, out int inputTokens, out int outputTokens, out int cacheCreationTokens, out int cacheReadTokens)
        {
            var response = JObject.Parse(responseJSON);
            var usage = response["usage"];

            inputTokens = usage?["input_tokens"]?.Value<int>() ?? 0;
            outputTokens = usage?["output_tokens"]?.Value<int>() ?? 0;
            cacheCreationTokens = usage?["cache_creation_input_tokens"]?.Value<int>() ?? 0;
            cacheReadTokens = usage?["cache_read_input_tokens"]?.Value<int>() ?? 0;
        }

        public static void HasToolUse(string responseJSON, out bool result)
        {
            var response = JObject.Parse(responseJSON);
            var content = (JArray)response["content"];

            result = content.Any(b => (string)b["type"] == "tool_use");
        }

        public static void GetToolCallCount(string responseJSON, out int count)
        {
            var response = JObject.Parse(responseJSON);
            var content = (JArray)response["content"];

            count = content.Count(b => (string)b["type"] == "tool_use");
        }

        public static void GetToolCall(string responseJSON, int index, out string toolCallId, out string toolName, out string inputJSON)
        {
            var response = JObject.Parse(responseJSON);
            var content = (JArray)response["content"];

            var toolUseBlocks = content.Where(b => (string)b["type"] == "tool_use").ToList();
            var block = toolUseBlocks[index];

            toolCallId = (string)block["id"];
            toolName = (string)block["name"];
            inputJSON = block["input"].ToString(Formatting.None);
        }

        public static void GetThinkingText(string responseJSON, out string thinkingText)
        {
            var response = JObject.Parse(responseJSON);
            var content = (JArray)response["content"];

            var thinkingBlocks = content
                .Where(b => (string)b["type"] == "thinking")
                .Select(b => (string)b["thinking"]);

            thinkingText = string.Join("", thinkingBlocks);
        }

        public static void GetModel(string responseJSON, out string model)
        {
            var response = JObject.Parse(responseJSON);
            model = (string)response["model"] ?? "";
        }

        public static void GetResponseId(string responseJSON, out string responseId)
        {
            var response = JObject.Parse(responseJSON);
            responseId = (string)response["id"] ?? "";
        }
    }
}
