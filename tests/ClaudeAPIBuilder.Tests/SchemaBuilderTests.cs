using Newtonsoft.Json.Linq;
using Xunit;
using static ClaudeAPIBuilder.ClaudeAPIBuilder;

namespace ClaudeAPIBuilder.Tests
{
    public class SchemaBuilderTests
    {

        [Fact]
        [Trait("Category", "Unit")]
        public void NewSchema_CreatesEmptyObjectSchema()
        {
NewSchema(out string json);

            var obj = JObject.Parse(json);
            Assert.Equal("object", (string)obj["type"]);
            Assert.NotNull(obj["properties"]);
            Assert.Empty((JObject)obj["properties"]);
            Assert.NotNull(obj["required"]);
            Assert.Empty((JArray)obj["required"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void BuildSchemaProperty_AddsRequiredProperty()
        {
NewSchema(out string json);
BuildSchemaProperty(json, "city", "string", "The city name", true, out string updated);

            var obj = JObject.Parse(updated);
            var cityProp = obj["properties"]["city"];
            Assert.Equal("string", (string)cityProp["type"]);
            Assert.Equal("The city name", (string)cityProp["description"]);
            Assert.Contains("city", ((JArray)obj["required"]).ToObject<string[]>());
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void BuildSchemaProperty_AddsOptionalProperty()
        {
NewSchema(out string json);
BuildSchemaProperty(json, "units", "string", "Temperature units", false, out string updated);

            var obj = JObject.Parse(updated);
            Assert.Equal("string", (string)obj["properties"]["units"]["type"]);
            Assert.Empty((JArray)obj["required"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void BuildSchemaProperty_MultipleProperties_BuildsCorrectSchema()
        {
NewSchema(out string json);
BuildSchemaProperty(json, "city", "string", "The city name", true, out string step1);
BuildSchemaProperty(step1, "units", "string", "Temperature units", false, out string step2);

            var obj = JObject.Parse(step2);
            Assert.Equal(2, ((JObject)obj["properties"]).Count);
            var required = ((JArray)obj["required"]).ToObject<string[]>();
            Assert.Single(required);
            Assert.Equal("city", required[0]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void BuildSchemaProperty_EmptyDescription_OmitsDescriptionField()
        {
NewSchema(out string json);
BuildSchemaProperty(json, "count", "integer", "", false, out string updated);

            var obj = JObject.Parse(updated);
            Assert.Null(obj["properties"]["count"]["description"]);
        }
    }
}
