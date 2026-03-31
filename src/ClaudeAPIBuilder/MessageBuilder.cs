using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeAPIBuilder
{
    public partial class ClaudeAPIBuilder
    {
        public static void AddUserMessage(string requestJSON, string messageText, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["messages"] == null)
                request["messages"] = new JArray();

            ((JArray)request["messages"]).Add(new JObject
            {
                ["role"] = "user",
                ["content"] = messageText
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AddAssistantMessage(string requestJSON, string messageText, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["messages"] == null)
                request["messages"] = new JArray();

            ((JArray)request["messages"]).Add(new JObject
            {
                ["role"] = "assistant",
                ["content"] = messageText
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AddUserImageMessage(string requestJSON, string messageText, string base64Data, string mediaType, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["messages"] == null)
                request["messages"] = new JArray();

            var content = new JArray
            {
                new JObject
                {
                    ["type"] = "image",
                    ["source"] = new JObject
                    {
                        ["type"] = "base64",
                        ["media_type"] = mediaType,
                        ["data"] = base64Data
                    }
                },
                new JObject
                {
                    ["type"] = "text",
                    ["text"] = messageText
                }
            };

            ((JArray)request["messages"]).Add(new JObject
            {
                ["role"] = "user",
                ["content"] = content
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AddUserDocumentMessage(string requestJSON, string messageText, string base64Data, string mediaType, string title, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["messages"] == null)
                request["messages"] = new JArray();

            var docSource = new JObject
            {
                ["type"] = "base64",
                ["media_type"] = mediaType,
                ["data"] = base64Data
            };

            var docBlock = new JObject
            {
                ["type"] = "document",
                ["source"] = docSource
            };

            if (!string.IsNullOrEmpty(title))
                docBlock["title"] = title;

            var content = new JArray
            {
                docBlock,
                new JObject
                {
                    ["type"] = "text",
                    ["text"] = messageText
                }
            };

            ((JArray)request["messages"]).Add(new JObject
            {
                ["role"] = "user",
                ["content"] = content
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void BeginMessage(string requestJSON, string role, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);

            if (request["messages"] == null)
                request["messages"] = new JArray();

            var message = new JObject
            {
                ["role"] = role,
                ["content"] = new JArray()
            };

            ((JArray)request["messages"]).Add(message);
            request["_building"] = true;

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AppendTextBlock(string requestJSON, string blockText, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            var messages = (JArray)request["messages"];
            var lastMessage = (JObject)messages[messages.Count - 1];

            ((JArray)lastMessage["content"]).Add(new JObject
            {
                ["type"] = "text",
                ["text"] = blockText
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AppendImageBlock(string requestJSON, string base64Data, string mediaType, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            var messages = (JArray)request["messages"];
            var lastMessage = (JObject)messages[messages.Count - 1];

            ((JArray)lastMessage["content"]).Add(new JObject
            {
                ["type"] = "image",
                ["source"] = new JObject
                {
                    ["type"] = "base64",
                    ["media_type"] = mediaType,
                    ["data"] = base64Data
                }
            });

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void AppendDocumentBlock(string requestJSON, string base64Data, string mediaType, string title, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            var messages = (JArray)request["messages"];
            var lastMessage = (JObject)messages[messages.Count - 1];

            var docBlock = new JObject
            {
                ["type"] = "document",
                ["source"] = new JObject
                {
                    ["type"] = "base64",
                    ["media_type"] = mediaType,
                    ["data"] = base64Data
                }
            };

            if (!string.IsNullOrEmpty(title))
                docBlock["title"] = title;

            ((JArray)lastMessage["content"]).Add(docBlock);

            updatedRequestJSON = request.ToString(Formatting.None);
        }

        public static void EndMessage(string requestJSON, out string updatedRequestJSON)
        {
            var request = JObject.Parse(requestJSON);
            request.Remove("_building");
            updatedRequestJSON = request.ToString(Formatting.None);
        }
    }
}
