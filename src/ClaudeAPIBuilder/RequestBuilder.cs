using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeAPIBuilder
{
    public partial class ClaudeAPIBuilder
    {
        public static void NewRequest(string model, int maxTokens, out string requestJSON)
        {
            var request = new JObject
            {
                ["model"] = model,
                ["max_tokens"] = maxTokens
            };
            requestJSON = request.ToString(Formatting.None);
        }

        public static void SetSystemPrompt(string requestJSON, string systemPrompt, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            request["system"] = systemPrompt;
            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void SetTemperature(string requestJSON, decimal temperature, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            request["temperature"] = temperature;
            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void SetTopP(string requestJSON, decimal topP, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            request["top_p"] = topP;
            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void SetTopK(string requestJSON, int topK, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            request["top_k"] = topK;
            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AddStopSequence(string requestJSON, string sequence, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["stop_sequences"] == null)
                request["stop_sequences"] = new JArray();

            ((JArray)request["stop_sequences"]).Add(sequence);
            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void EnableThinking(string requestJSON, int budgetTokens, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            request["thinking"] = new JObject
            {
                ["type"] = "enabled",
                ["budget_tokens"] = budgetTokens
            };
            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void DisableThinking(string requestJSON, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            request.Remove("thinking");
            updatedRequestJSON = request.ToString(Formatting.None);
        }
    }
}
