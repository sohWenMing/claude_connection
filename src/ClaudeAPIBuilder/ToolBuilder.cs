using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeAPIBuilder
{
    public partial class ClaudeAPIBuilder
    {
        public static void AddTool(string requestJSON, string toolName, string toolDescription, string inputSchemaJSON, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["tools"] == null)
                request["tools"] = new JArray();

            var tool = new JObject
            {
                ["name"] = toolName,
                ["description"] = toolDescription,
                ["input_schema"] = JObject.Parse(inputSchemaJSON)
            };

            ((JArray)request["tools"]).Add(tool);
            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void SetToolChoice(string requestJSON, string choiceType, string toolName, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (choiceType == "tool")
            {
                request["tool_choice"] = new JObject
                {
                    ["type"] = "tool",
                    ["name"] = toolName
                };
            }
            else
            {
                request["tool_choice"] = new JObject
                {
                    ["type"] = choiceType
                };
            }

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AddAssistantRawResponse(string requestJSON, string rawResponseJSON, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            var response = JObject.Parse(rawResponseJSON);

            if (request["messages"] == null)
                request["messages"] = new JArray();

            var contentBlocks = response["content"];

            ((JArray)request["messages"]).Add(new JObject
            {
                ["role"] = "assistant",
                ["content"] = contentBlocks.DeepClone()
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AddToolResult(string requestJSON, string toolUseId, string content, bool isError, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["messages"] == null)
                request["messages"] = new JArray();

            ((JArray)request["messages"]).Add(new JObject
            {
                ["role"] = "user",
                ["content"] = new JArray
                {
                    new JObject
                    {
                        ["type"] = "tool_result",
                        ["tool_use_id"] = toolUseId,
                        ["content"] = content,
                        ["is_error"] = isError
                    }
                }
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }
    }
}
