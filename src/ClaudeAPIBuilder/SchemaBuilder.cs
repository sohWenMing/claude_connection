using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ClaudeAPIBuilder
{
    public partial class ClaudeAPIBuilder
    {
        public static void NewSchema(out string schemaJSON)
        {
            var schema = new JObject
            {
                ["type"] = "object",
                ["properties"] = new JObject(),
                ["required"] = new JArray()
            };
            schemaJSON = schema.ToString(Formatting.None);
        }

        public static void BuildSchemaProperty(string schemaJSON, string propertyName, string propertyType, string propertyDescription, bool isRequired, out string updatedSchemaJSON)
        {
            var schema = JObject.Parse(schemaJSON);

            var prop = new JObject
            {
                ["type"] = propertyType
            };

            if (!string.IsNullOrEmpty(propertyDescription))
                prop["description"] = propertyDescription;

            ((JObject)schema["properties"])[propertyName] = prop;

            if (isRequired)
                ((JArray)schema["required"]).Add(propertyName);

            updatedSchemaJSON = schema.ToString(Formatting.None);
        }
    }
}
