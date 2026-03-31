using Newtonsoft.Json.Linq;
using Xunit;
using static ClaudeAPIBuilder.ClaudeAPIBuilder;

namespace ClaudeAPIBuilder.Tests
{
    public class MessageBuilderTests
    {

        private string CreateRequest()
        {
NewRequest("claude-sonnet-4-5", 4096, out string json);
            return json;
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddUserMessage_AppendsUserMessageToMessages()
        {
            var json = CreateRequest();
AddUserMessage(json, "Hello Claude", out string updated);

            var obj = JObject.Parse(updated);
            var messages = (JArray)obj["messages"];
            Assert.Single(messages);
            Assert.Equal("user", (string)messages[0]["role"]);
            Assert.Equal("Hello Claude", (string)messages[0]["content"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddAssistantMessage_AppendsAssistantMessage()
        {
            var json = CreateRequest();
AddUserMessage(json, "Hi", out string step1);
AddAssistantMessage(step1, "Hello! How can I help?", out string step2);

            var obj = JObject.Parse(step2);
            var messages = (JArray)obj["messages"];
            Assert.Equal(2, messages.Count);
            Assert.Equal("assistant", (string)messages[1]["role"]);
            Assert.Equal("Hello! How can I help?", (string)messages[1]["content"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddUserImageMessage_CreatesImageAndTextBlocks()
        {
            var json = CreateRequest();
AddUserImageMessage(json, "What is this?", "base64data", "image/png", out string updated);

            var obj = JObject.Parse(updated);
            var messages = (JArray)obj["messages"];
            Assert.Single(messages);
            Assert.Equal("user", (string)messages[0]["role"]);

            var content = (JArray)messages[0]["content"];
            Assert.Equal(2, content.Count);

            Assert.Equal("image", (string)content[0]["type"]);
            Assert.Equal("base64", (string)content[0]["source"]["type"]);
            Assert.Equal("image/png", (string)content[0]["source"]["media_type"]);
            Assert.Equal("base64data", (string)content[0]["source"]["data"]);

            Assert.Equal("text", (string)content[1]["type"]);
            Assert.Equal("What is this?", (string)content[1]["text"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddUserDocumentMessage_CreatesDocumentAndTextBlocks()
        {
            var json = CreateRequest();
AddUserDocumentMessage(json, "Summarize this", "pdfdata", "application/pdf", "My Doc", out string updated);

            var obj = JObject.Parse(updated);
            var content = (JArray)obj["messages"][0]["content"];

            Assert.Equal("document", (string)content[0]["type"]);
            Assert.Equal("base64", (string)content[0]["source"]["type"]);
            Assert.Equal("application/pdf", (string)content[0]["source"]["media_type"]);
            Assert.Equal("My Doc", (string)content[0]["title"]);
            Assert.Equal("text", (string)content[1]["type"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddUserDocumentMessage_EmptyTitle_OmitsTitleField()
        {
            var json = CreateRequest();
AddUserDocumentMessage(json, "Summarize", "pdfdata", "application/pdf", "", out string updated);

            var obj = JObject.Parse(updated);
            var docBlock = obj["messages"][0]["content"][0];
            Assert.Null(docBlock["title"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void BeginMessage_CreatesMessageWithEmptyContentArray()
        {
            var json = CreateRequest();
BeginMessage(json, "user", out string updated);

            var obj = JObject.Parse(updated);
            var messages = (JArray)obj["messages"];
            Assert.Single(messages);
            Assert.Equal("user", (string)messages[0]["role"]);
            Assert.NotNull(messages[0]["content"]);
            Assert.Empty((JArray)messages[0]["content"]);
            Assert.True((bool)obj["_building"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AppendTextBlock_AddsTextBlockToCurrentMessage()
        {
            var json = CreateRequest();
BeginMessage(json, "user", out string begun);
AppendTextBlock(begun, "First paragraph", out string updated);

            var obj = JObject.Parse(updated);
            var content = (JArray)obj["messages"][0]["content"];
            Assert.Single(content);
            Assert.Equal("text", (string)content[0]["type"]);
            Assert.Equal("First paragraph", (string)content[0]["text"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AppendImageBlock_AddsImageBlockToCurrentMessage()
        {
            var json = CreateRequest();
BeginMessage(json, "user", out string begun);
AppendImageBlock(begun, "imgdata", "image/jpeg", out string updated);

            var obj = JObject.Parse(updated);
            var content = (JArray)obj["messages"][0]["content"];
            Assert.Single(content);
            Assert.Equal("image", (string)content[0]["type"]);
            Assert.Equal("base64", (string)content[0]["source"]["type"]);
            Assert.Equal("image/jpeg", (string)content[0]["source"]["media_type"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AppendDocumentBlock_AddsDocumentBlockToCurrentMessage()
        {
            var json = CreateRequest();
BeginMessage(json, "user", out string begun);
AppendDocumentBlock(begun, "docdata", "application/pdf", "Report", out string updated);

            var obj = JObject.Parse(updated);
            var content = (JArray)obj["messages"][0]["content"];
            Assert.Single(content);
            Assert.Equal("document", (string)content[0]["type"]);
            Assert.Equal("Report", (string)content[0]["title"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void EndMessage_RemovesBuildingFlag()
        {
            var json = CreateRequest();
BeginMessage(json, "user", out string begun);
AppendTextBlock(begun, "Hello", out string withText);
EndMessage(withText, out string ended);

            var obj = JObject.Parse(ended);
            Assert.Null(obj["_building"]);
            Assert.Single((JArray)obj["messages"]);
            Assert.Single((JArray)obj["messages"][0]["content"]);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void MultiBlock_FullWorkflow_BuildsCorrectMessage()
        {
            var json = CreateRequest();
BeginMessage(json, "user", out string step1);
AppendTextBlock(step1, "Look at this image:", out string step2);
AppendImageBlock(step2, "imgdata", "image/png", out string step3);
AppendTextBlock(step3, "What do you see?", out string step4);
EndMessage(step4, out string final);

            var obj = JObject.Parse(final);
            var content = (JArray)obj["messages"][0]["content"];
            Assert.Equal(3, content.Count);
            Assert.Equal("text", (string)content[0]["type"]);
            Assert.Equal("image", (string)content[1]["type"]);
            Assert.Equal("text", (string)content[2]["type"]);
            Assert.Null(obj["_building"]);
        }
    }
}
