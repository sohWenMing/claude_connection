# Claude API Library for OutSystems 11 — Architecture & Design Reference

## 1. Problem Statement

The Claude Messages API (`POST /v1/messages`) requires deeply nested, polymorphic JSON payloads. OutSystems 11 structures cannot represent:

- **Union types** — `content` can be a `string` or an `array` of content blocks
- **Polymorphic arrays** — a content array can mix text blocks, image blocks, tool_use blocks, and tool_result blocks, each with a different shape
- **Arbitrary JSON schemas** — tool definitions require an `input_schema` field that accepts any valid JSON Schema
- **Conditional nesting** — features like extended thinking, cache control, and document blocks add optional deeply-nested structures

This means you cannot use OutSystems' built-in `JSON Serialize` on OS structures to produce a valid Claude API payload for anything beyond the simplest text-only case.

The team consuming this library is low-code focused. They need to call normal OutSystems Server Actions with simple text/number/boolean parameters — not construct JSON manually.

## 2. Solution: Two-Layer Architecture

```
┌─────────────────────────────────────────────────────────┐
│                   YOUR TEAM'S CODE                       │
│                                                          │
│  Uses high-level Server Actions like:                    │
│    Claude_SimpleChat(SystemPrompt, UserMessage, ...)     │
│    Claude_NewRequest / Claude_AddTool / etc.             │
│                                                          │
├──────────────────────────────────────────────────────────┤
│              OUTSYSTEMS MODULE: Claude_API                │
│                                                          │
│  - High-level Server Actions (SimpleChat, ChatWithHistory)│
│  - Builder wrapper Server Actions                        │
│  - Output Structures (Claude_Response, Claude_ToolCall)  │
│  - Site Properties (APIKey, DefaultModel, BaseURL)       │
│  - Error handling and defaults                           │
│                                                          │
├──────────────────────────────────────────────────────────┤
│          C# EXTENSION: ClaudeAPIBuilder                  │
│                                                          │
│  - JSON builder actions (Newtonsoft.Json / JObject)      │
│  - Response parser actions                               │
│  - HTTP client action (POST to Claude API)               │
│  - All JSON complexity encapsulated here                 │
│                                                          │
├──────────────────────────────────────────────────────────┤
│              CLAUDE MESSAGES API                          │
│              POST /v1/messages                            │
└─────────────────────────────────────────────────────────┘
```

**Layer 1 — C# Extension (`ClaudeAPIBuilder`):** Handles all JSON construction and parsing. Exposes simple actions that take and return `Text` (JSON strings). Uses `Newtonsoft.Json` internally. Published via Integration Studio.

**Layer 2 — OutSystems Module (`Claude_API`):** Wraps the extension into high-level Server Actions with OS Structures for outputs. Manages API key via Site Property, provides sensible defaults, handles errors. Built in Service Studio.

## 3. Core Design Pattern: Stateless JSON Builder

Every builder action follows the same contract:

```
Text in (RequestJSON) → Action → Text out (modified RequestJSON)
```

The JSON string **is** the state. There are no in-memory handles, no session objects, no cleanup required. Each action:

1. Parses the incoming JSON string into a `JObject`
2. Mutates it (adds a property, appends to an array, nests an object)
3. Serializes back to a string and returns it

This makes the pattern:

- **Stateless** — no memory management concerns
- **Serializable** — the `Text` variable can be stored in DB, passed between actions, logged for debugging
- **Composable** — each action enriches the previous result
- **Debuggable** — at any point, the developer can inspect the `RequestJSON` variable to see the exact payload being constructed

The pipeline looks like:

```
"" ──NewRequest──────► {"model":"...","max_tokens":4096}
   ──SetSystem───────► {"model":"...","max_tokens":4096,"system":"..."}
   ──AddUserMessage──► {"model":"...","max_tokens":4096,"system":"...","messages":[{...}]}
   ──AddTool─────────► {"model":"...","max_tokens":4096,"system":"...","messages":[{...}],"tools":[{...}]}
   ──AddTool─────────► {"model":"...","max_tokens":4096,"system":"...","messages":[{...}],"tools":[{...},{...}]}
```

## 4. C# Extension: ClaudeAPIBuilder

All actions are exposed to OutSystems as extension actions with `Text`, `Integer`, `Boolean`, and `Decimal` parameters only.

### 4.1 Request Configuration Actions

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `NewRequest` | `Model` (Text), `MaxTokens` (Integer) | `RequestJSON` (Text) | Creates the base request object |
| `SetSystemPrompt` | `RequestJSON` (Text), `SystemPrompt` (Text) | `RequestJSON` (Text) | Sets the system prompt as a string |
| `SetTemperature` | `RequestJSON` (Text), `Temperature` (Decimal) | `RequestJSON` (Text) | Sets temperature (0.0–1.0) |
| `SetTopP` | `RequestJSON` (Text), `TopP` (Decimal) | `RequestJSON` (Text) | Sets nucleus sampling parameter |
| `SetTopK` | `RequestJSON` (Text), `TopK` (Integer) | `RequestJSON` (Text) | Sets top-k sampling parameter |
| `AddStopSequence` | `RequestJSON` (Text), `Sequence` (Text) | `RequestJSON` (Text) | Adds a custom stop sequence |
| `EnableThinking` | `RequestJSON` (Text), `BudgetTokens` (Integer) | `RequestJSON` (Text) | Enables extended thinking with token budget |
| `DisableThinking` | `RequestJSON` (Text) | `RequestJSON` (Text) | Disables extended thinking |

### 4.2 Message Building Actions — Simple

For the most common case: single-content text messages.

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `AddUserMessage` | `RequestJSON` (Text), `Text` (Text) | `RequestJSON` (Text) | Appends a user message with text content |
| `AddAssistantMessage` | `RequestJSON` (Text), `Text` (Text) | `RequestJSON` (Text) | Appends an assistant message with text content |
| `AddUserImageMessage` | `RequestJSON` (Text), `Text` (Text), `Base64Data` (Text), `MediaType` (Text) | `RequestJSON` (Text) | Appends a user message with text + inline image |
| `AddUserDocumentMessage` | `RequestJSON` (Text), `Text` (Text), `Base64Data` (Text), `MediaType` (Text), `Title` (Text) | `RequestJSON` (Text) | Appends a user message with text + PDF document |

### 4.3 Message Building Actions — Multi-Block

For advanced cases where a single message contains multiple content blocks of different types.

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `BeginMessage` | `RequestJSON` (Text), `Role` (Text) | `RequestJSON` (Text) | Starts a new message with a content array (role = "user" or "assistant") |
| `AppendTextBlock` | `RequestJSON` (Text), `Text` (Text) | `RequestJSON` (Text) | Adds a text content block to the current message |
| `AppendImageBlock` | `RequestJSON` (Text), `Base64Data` (Text), `MediaType` (Text) | `RequestJSON` (Text) | Adds an image content block to the current message |
| `AppendDocumentBlock` | `RequestJSON` (Text), `Base64Data` (Text), `MediaType` (Text), `Title` (Text) | `RequestJSON` (Text) | Adds a document content block to the current message |
| `EndMessage` | `RequestJSON` (Text) | `RequestJSON` (Text) | Closes the current multi-block message |

`MediaType` values: `"image/jpeg"`, `"image/png"`, `"image/gif"`, `"image/webp"` for images; `"application/pdf"` for documents.

### 4.4 Tool Definition Actions

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `AddTool` | `RequestJSON` (Text), `Name` (Text), `Description` (Text), `InputSchemaJSON` (Text) | `RequestJSON` (Text) | Registers a tool Claude can invoke |
| `SetToolChoice` | `RequestJSON` (Text), `ChoiceType` (Text), `ToolName` (Text) | `RequestJSON` (Text) | Sets tool_choice. ChoiceType: `"auto"`, `"any"`, `"tool"`, `"none"`. ToolName only used when ChoiceType = `"tool"` |

### 4.5 Tool Result Actions (for the agentic loop)

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `AddAssistantRawResponse` | `RequestJSON` (Text), `RawResponseJSON` (Text) | `RequestJSON` (Text) | Adds Claude's full response as an assistant message (preserves tool_use blocks in content array) |
| `AddToolResult` | `RequestJSON` (Text), `ToolUseId` (Text), `Content` (Text), `IsError` (Boolean) | `RequestJSON` (Text) | Adds a tool_result message for a specific tool call |

### 4.6 Response Parsing Actions

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `GetResponseText` | `ResponseJSON` (Text) | `Text` (Text) | Extracts all text content blocks concatenated |
| `GetStopReason` | `ResponseJSON` (Text) | `StopReason` (Text) | Returns stop_reason: `"end_turn"`, `"tool_use"`, `"max_tokens"`, `"stop_sequence"` |
| `GetUsage` | `ResponseJSON` (Text) | `InputTokens` (Integer), `OutputTokens` (Integer), `CacheCreationTokens` (Integer), `CacheReadTokens` (Integer) | Extracts token usage |
| `HasToolUse` | `ResponseJSON` (Text) | `Result` (Boolean) | Returns True if response contains any tool_use blocks |
| `GetToolCallCount` | `ResponseJSON` (Text) | `Count` (Integer) | Counts tool_use blocks in response |
| `GetToolCall` | `ResponseJSON` (Text), `Index` (Integer) | `Id` (Text), `Name` (Text), `InputJSON` (Text) | Extracts a specific tool call by zero-based index |
| `GetThinkingText` | `ResponseJSON` (Text) | `Text` (Text) | Extracts thinking block content (when extended thinking is enabled) |
| `GetModel` | `ResponseJSON` (Text) | `Model` (Text) | Returns the model string from the response |
| `GetResponseId` | `ResponseJSON` (Text) | `Id` (Text) | Returns the message ID |

### 4.7 HTTP Action

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `CallClaudeAPI` | `RequestJSON` (Text), `APIKey` (Text), `BaseURL` (Text) | `ResponseJSON` (Text), `StatusCode` (Integer), `ErrorMessage` (Text) | POSTs to the Claude Messages API with proper headers |

HTTP headers set by `CallClaudeAPI`:
- `Content-Type: application/json`
- `x-api-key: {APIKey}`
- `anthropic-version: 2023-06-01`

### 4.8 Schema Helper Actions

| Action | Inputs | Output | Purpose |
|--------|--------|--------|---------|
| `BuildSchemaProperty` | `SchemaJSON` (Text), `PropertyName` (Text), `PropertyType` (Text), `Description` (Text), `IsRequired` (Boolean) | `SchemaJSON` (Text) | Incrementally builds a JSON Schema object. PropertyType: `"string"`, `"number"`, `"integer"`, `"boolean"`, `"array"`, `"object"` |
| `NewSchema` | (none) | `SchemaJSON` (Text) | Creates an empty object schema |

These allow building tool input schemas without writing raw JSON:

```
SchemaJSON = NewSchema()
SchemaJSON = BuildSchemaProperty(SchemaJSON, "city", "string", "The city name", True)
SchemaJSON = BuildSchemaProperty(SchemaJSON, "units", "string", "Temperature units", False)
```

Produces: `{"type":"object","properties":{"city":{"type":"string","description":"The city name"},"units":{"type":"string","description":"Temperature units"}},"required":["city"]}`

## 5. C# Implementation Pattern

Every builder action follows the same internal pattern using `Newtonsoft.Json.Linq`:

```csharp
using Newtonsoft.Json.Linq;

// Example: AddUserMessage
public string MssAddUserMessage(string ssRequestJSON, string ssText)
{
    var request = JObject.Parse(ssRequestJSON);

    if (request["messages"] == null)
        request["messages"] = new JArray();

    ((JArray)request["messages"]).Add(new JObject
    {
        ["role"] = "user",
        ["content"] = ssText
    });

    return request.ToString(Formatting.None);
}

// Example: AddTool
public string MssAddTool(string ssRequestJSON, string ssName,
    string ssDescription, string ssInputSchemaJSON)
{
    var request = JObject.Parse(ssRequestJSON);

    if (request["tools"] == null)
        request["tools"] = new JArray();

    var tool = new JObject
    {
        ["name"] = ssName,
        ["description"] = ssDescription,
        ["input_schema"] = JObject.Parse(ssInputSchemaJSON)
    };

    ((JArray)request["tools"]).Add(tool);
    return request.ToString(Formatting.None);
}

// Example: AddAssistantRawResponse
// Preserves tool_use blocks so Claude can see its own prior tool calls
public string MssAddAssistantRawResponse(string ssRequestJSON, string ssRawResponseJSON)
{
    var request = JObject.Parse(ssRequestJSON);
    var response = JObject.Parse(ssRawResponseJSON);

    var contentBlocks = response["content"];

    ((JArray)request["messages"]).Add(new JObject
    {
        ["role"] = "assistant",
        ["content"] = contentBlocks.DeepClone()
    });

    return request.ToString(Formatting.None);
}

// Example: AddToolResult
public string MssAddToolResult(string ssRequestJSON, string ssToolUseId,
    string ssContent, bool ssIsError)
{
    var request = JObject.Parse(ssRequestJSON);

    ((JArray)request["messages"]).Add(new JObject
    {
        ["role"] = "user",
        ["content"] = new JArray
        {
            new JObject
            {
                ["type"] = "tool_result",
                ["tool_use_id"] = ssToolUseId,
                ["content"] = ssContent,
                ["is_error"] = ssIsError
            }
        }
    });

    return request.ToString(Formatting.None);
}

// Example: CallClaudeAPI
public void MssCallClaudeAPI(string ssRequestJSON, string ssAPIKey,
    string ssBaseURL, out string ssResponseJSON, out int ssStatusCode,
    out string ssErrorMessage)
{
    ssResponseJSON = "";
    ssStatusCode = 0;
    ssErrorMessage = "";

    try
    {
        using (var client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("x-api-key", ssAPIKey);
            client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

            var content = new StringContent(ssRequestJSON, Encoding.UTF8, "application/json");
            var response = client.PostAsync(ssBaseURL, content).Result;

            ssStatusCode = (int)response.StatusCode;
            ssResponseJSON = response.Content.ReadAsStringAsync().Result;

            if (!response.IsSuccessStatusCode)
            {
                var errorObj = JObject.Parse(ssResponseJSON);
                ssErrorMessage = errorObj["error"]?["message"]?.ToString()
                    ?? $"HTTP {ssStatusCode}";
            }
        }
    }
    catch (Exception ex)
    {
        ssStatusCode = 0;
        ssErrorMessage = ex.InnerException?.Message ?? ex.Message;
    }
}
```

Note: The C# source code uses clean method and parameter names (e.g., `AddUserMessage`, `requestJSON`). When imported into Integration Studio via "Import Actions from .NET Assembly," IS adds its own internal prefixes (`Mss` for methods, `ss` for parameters) in the generated wrapper code. You do not write these prefixes yourself.

## 6. OutSystems Module: Claude_API

### 6.1 Site Properties

| Name | Type | Default | Purpose |
|------|------|---------|---------|
| `Claude_APIKey` | Text | (empty) | Anthropic API key. Set in Service Center. |
| `Claude_DefaultModel` | Text | `claude-sonnet-4-5` | Default model when not specified by caller |
| `Claude_DefaultMaxTokens` | Integer | `4096` | Default max_tokens when not specified |
| `Claude_BaseURL` | Text | `https://api.anthropic.com/v1/messages` | API endpoint URL |
| `Claude_DefaultThinkingBudget` | Integer | `0` | Default thinking budget. 0 = disabled. |

### 6.2 Output Structures

**Claude_Response:**

| Attribute | Type | Description |
|-----------|------|-------------|
| Success | Boolean | True if API returned 2xx |
| ResponseText | Text | All text content blocks concatenated |
| StopReason | Text | `"end_turn"`, `"tool_use"`, `"max_tokens"`, `"stop_sequence"` |
| HasToolCalls | Boolean | True if response contains tool_use blocks |
| ThinkingText | Text | Content of thinking blocks (empty if thinking not enabled) |
| InputTokens | Integer | Input tokens consumed |
| OutputTokens | Integer | Output tokens generated |
| ErrorMessage | Text | Error description if Success = False |
| RawResponseJSON | Text | Full raw API response (for advanced use / tool loop) |

**Claude_ToolCall:**

| Attribute | Type | Description |
|-----------|------|-------------|
| Id | Text | Tool use ID (needed for tool_result) |
| Name | Text | Tool name that was invoked |
| InputJSON | Text | Tool input as JSON string |

**Claude_MessageItem:**

| Attribute | Type | Description |
|-----------|------|-------------|
| Role | Text | `"user"` or `"assistant"` |
| Content | Text | Message text content |

### 6.3 High-Level Server Actions

**Claude_SimpleChat** — Covers 90% of use cases.

- Inputs: `SystemPrompt` (Text), `UserMessage` (Text), `Model` (Text, optional), `MaxTokens` (Integer, optional)
- Output: `Claude_Response`
- Implementation: `NewRequest` → `SetSystem` → `AddUserMessage` → `CallClaudeAPI` → parse into `Claude_Response`

**Claude_ChatWithHistory** — Multi-turn conversations.

- Inputs: `SystemPrompt` (Text), `MessageHistory` (List of Claude_MessageItem), `Model` (Text, optional), `MaxTokens` (Integer, optional)
- Output: `Claude_Response`
- Implementation: `NewRequest` → `SetSystem` → loop through `MessageHistory` calling `AddUserMessage`/`AddAssistantMessage` → `CallClaudeAPI` → parse

**Claude_ChatWithThinking** — Extended thinking mode.

- Inputs: `SystemPrompt` (Text), `UserMessage` (Text), `ThinkingBudget` (Integer), `Model` (Text, optional), `MaxTokens` (Integer, optional)
- Output: `Claude_Response` (ThinkingText populated)
- Implementation: `NewRequest` → `SetSystem` → `EnableThinking` → `AddUserMessage` → `CallClaudeAPI` → parse

**Claude_GetToolCalls** — Extract tool calls from a response.

- Inputs: `RawResponseJSON` (Text)
- Output: List of `Claude_ToolCall`
- Implementation: calls `GetToolCallCount` then loops calling `GetToolCall` to build the list

**Claude_SendRawRequest** — Escape hatch for builder-pattern users.

- Inputs: `RequestJSON` (Text)
- Output: `Claude_Response`
- Implementation: `CallClaudeAPI` with Site Property APIKey and BaseURL → parse

### 6.4 Builder Wrapper Server Actions

Thin wrappers around each C# extension action that inject Site Property defaults. Named with `Claude_` prefix:

`Claude_NewRequest`, `Claude_SetSystem`, `Claude_SetTemperature`, `Claude_AddUserMessage`, `Claude_AddAssistantMessage`, `Claude_AddTool`, `Claude_SetToolChoice`, `Claude_AddAssistantRawResponse`, `Claude_AddToolResult`, `Claude_EnableThinking`, `Claude_BeginMessage`, `Claude_AppendTextBlock`, `Claude_AppendImageBlock`, `Claude_EndMessage`, `Claude_NewSchema`, `Claude_BuildSchemaProperty`

## 7. Usage Examples

### 7.1 Simple Chat

What the developer drags onto their Server Action flow in Service Studio:

```
// One function call — that's it
Response = Claude_SimpleChat(
    "You are a helpful coding assistant.",
    "Explain what a REST API is in 3 sentences.",
    "",     // empty = use default model
    0       // 0 = use default max_tokens
)

// Use the result
If Response.Success
    OutputText = Response.ResponseText
Else
    ErrorMsg = Response.ErrorMessage
End If
```

### 7.2 Multi-Turn Conversation

```
// Build history list
MessageHistory = CreateList(Claude_MessageItem)
Append(MessageHistory, {Role: "user", Content: "My name is Alex"})
Append(MessageHistory, {Role: "assistant", Content: "Hello Alex! How can I help?"})
Append(MessageHistory, {Role: "user", Content: "What's my name?"})

Response = Claude_ChatWithHistory(
    "You are friendly and remember context.",
    MessageHistory,
    "",
    0
)
// Response.ResponseText → "Your name is Alex!"
```

### 7.3 Tool Use with Agentic Loop

This is the most complex pattern. The developer builds a flow like this:

```
// ── STEP 1: Build request with tools ──

RequestJSON = Claude_NewRequest("claude-sonnet-4-5", 4096)
RequestJSON = Claude_SetSystem(RequestJSON, "You are a weather assistant.")
RequestJSON = Claude_AddUserMessage(RequestJSON, "What's the weather in Singapore?")

// Define the tool schema (option A: raw JSON)
SchemaJSON = "{""type"":""object"",""properties"":{""city"":{""type"":""string""}},""required"":[""city""]}"

// Define the tool schema (option B: use schema builder — no JSON needed)
SchemaJSON = Claude_NewSchema()
SchemaJSON = Claude_BuildSchemaProperty(SchemaJSON, "city", "string", "City name", True)

// Register the tool
RequestJSON = Claude_AddTool(RequestJSON, "get_weather", "Get current weather for a city", SchemaJSON)

// ── STEP 2: Send and handle tool loop ──

Response = Claude_SendRawRequest(RequestJSON)

While Response.HasToolCalls = True

    // Get tool calls Claude wants to make
    ToolCalls = Claude_GetToolCalls(Response.RawResponseJSON)

    // Add Claude's response into the conversation (preserves tool_use blocks)
    RequestJSON = Claude_AddAssistantRawResponse(RequestJSON, Response.RawResponseJSON)

    // Process each tool call
    For Each toolCall in ToolCalls

        If toolCall.Name = "get_weather"
            // Developer's own action that calls a weather API
            weatherResult = GetWeatherFromAPI(toolCall.InputJSON)
            RequestJSON = Claude_AddToolResult(RequestJSON, toolCall.Id, weatherResult, False)
        End If

    End For

    // Send back to Claude with tool results
    Response = Claude_SendRawRequest(RequestJSON)

End While

// ── STEP 3: Done — Claude has the final answer ──
FinalAnswer = Response.ResponseText
```

### 7.4 Image Analysis

```
RequestJSON = Claude_NewRequest("claude-sonnet-4-5", 4096)
RequestJSON = Claude_SetSystem(RequestJSON, "You are an image analyst.")

// Base64Data comes from file upload or binary data conversion
RequestJSON = Claude_AddUserImageMessage(
    RequestJSON,
    "What do you see in this image?",
    Base64ImageData,
    "image/png"
)

Response = Claude_SendRawRequest(RequestJSON)
Analysis = Response.ResponseText
```

### 7.5 Extended Thinking

```
Response = Claude_ChatWithThinking(
    "You are a math tutor. Show your reasoning.",
    "Prove that the square root of 2 is irrational.",
    10000,    // thinking budget: 10k tokens
    "",
    16384     // higher max_tokens to accommodate thinking
)

Reasoning = Response.ThinkingText    // Claude's internal reasoning
Answer = Response.ResponseText        // Final polished answer
```

## 8. Tool Use Loop — Detailed Flow

The agentic loop is the most important pattern to understand. Here is exactly what happens at the API level:

**Round 1 — Initial request:**
```json
{
  "model": "claude-sonnet-4-5",
  "max_tokens": 4096,
  "system": "You are a weather assistant.",
  "messages": [
    {"role": "user", "content": "What's the weather in Singapore?"}
  ],
  "tools": [
    {"name": "get_weather", "description": "...", "input_schema": {...}}
  ]
}
```

**Round 1 — Claude responds with tool_use (stop_reason = "tool_use"):**
```json
{
  "content": [
    {"type": "text", "text": "I'll look up the weather for you."},
    {"type": "tool_use", "id": "toolu_abc123", "name": "get_weather", "input": {"city": "Singapore"}}
  ],
  "stop_reason": "tool_use"
}
```

**Round 2 — Send back with tool results:**

`AddAssistantRawResponse` adds Claude's full response as an assistant message. `AddToolResult` adds the result as a user message with a `tool_result` content block.

```json
{
  "model": "claude-sonnet-4-5",
  "max_tokens": 4096,
  "system": "You are a weather assistant.",
  "messages": [
    {"role": "user", "content": "What's the weather in Singapore?"},
    {"role": "assistant", "content": [
      {"type": "text", "text": "I'll look up the weather for you."},
      {"type": "tool_use", "id": "toolu_abc123", "name": "get_weather", "input": {"city": "Singapore"}}
    ]},
    {"role": "user", "content": [
      {"type": "tool_result", "tool_use_id": "toolu_abc123", "content": "32°C, sunny, humidity 75%"}
    ]}
  ],
  "tools": [
    {"name": "get_weather", "description": "...", "input_schema": {...}}
  ]
}
```

**Round 2 — Claude responds with final answer (stop_reason = "end_turn"):**
```json
{
  "content": [
    {"type": "text", "text": "The current weather in Singapore is 32°C and sunny with 75% humidity."}
  ],
  "stop_reason": "end_turn"
}
```

The loop ends because `stop_reason` is no longer `"tool_use"`.

## 9. Development Workflow: .NET Assembly Import

The C# code is developed and tested as a standalone .NET class library. The compiled DLL is then imported into Integration Studio using "Import Actions from .NET Assembly," which auto-creates all extension actions from the public methods.

### Step-by-step workflow:

1. **Cursor / IDE:** Develop and test the C# class library (`ClaudeAPIBuilder`) as a standard .NET solution targeting `netstandard2.0`
2. **Cursor / IDE:** Run `dotnet build` to compile the DLL (output: `src/ClaudeAPIBuilder/bin/Debug/netstandard2.0/ClaudeAPIBuilder.dll`)
3. **Cursor / IDE:** Run `dotnet test` to verify all unit and integration tests pass
4. **Integration Studio:** Create a new extension named `ClaudeAPIBuilder`
5. **Integration Studio:** Add `Newtonsoft.Json.dll` as a Resource (right-click Resources → Add Resource, set "Deploy to Target Directory" = Yes)
6. **Integration Studio:** Go to **Actions** → right-click → **Import Actions from .NET Assembly** → browse to the compiled `ClaudeAPIBuilder.dll`
7. **Integration Studio:** Select all public methods to import. IS auto-creates each action with correct parameter names, types, and directions. No manual action definition needed.
8. **Integration Studio:** Click **Verify** (compiles and validates)
9. **Integration Studio:** Click **1-Click Publish** to deploy to the OutSystems server
10. **Service Studio:** Create the `Claude_API` module, add a dependency on the `ClaudeAPIBuilder` extension, and build the Server Actions and Structures

When importing from .NET assembly, Integration Studio maps C# types to OutSystems types automatically (`string` → Text, `int` → Integer, `bool` → Boolean, `decimal` → Decimal). Parameters with the `out` keyword become Output parameters.

### File organization in this workspace:

```
claude_connection/
├── ClaudeAPIBuilder.sln                ← Solution file (references both projects)
├── ARCHITECTURE.md                     ← This document
├── INTEGRATION_STUDIO_ACTIONS.md       ← Action definitions and IS setup guide
├── DEPENDENCY_GRAPH.md                 ← Function implementation status tracker
├── ORCHESTRATOR.md                     ← Build orchestration instructions
├── .env.example                        ← Template for API key
├── .env                                ← Actual API key (NEVER commit or read)
├── .gitignore
│
├── src/
│   └── ClaudeAPIBuilder/               ← Class library (netstandard2.0)
│       ├── ClaudeAPIBuilder.csproj
│       ├── RequestBuilder.cs           ← NewRequest, SetSystemPrompt, SetTemperature, SetTopP, SetTopK, AddStopSequence, EnableThinking, DisableThinking
│       ├── MessageBuilder.cs           ← AddUserMessage, AddAssistantMessage, AddUserImageMessage, AddUserDocumentMessage, BeginMessage, AppendTextBlock, AppendImageBlock, AppendDocumentBlock, EndMessage
│       ├── ToolBuilder.cs              ← AddTool, SetToolChoice, AddAssistantRawResponse, AddToolResult
│       ├── ResponseParser.cs           ← GetResponseText, GetStopReason, GetUsage, HasToolUse, GetToolCallCount, GetToolCall, GetThinkingText, GetModel, GetResponseId
│       ├── HttpCaller.cs               ← CallClaudeAPI
│       └── SchemaBuilder.cs            ← NewSchema, BuildSchemaProperty
│
├── tests/
│   └── ClaudeAPIBuilder.Tests/         ← Test project (net9.0)
│       ├── ClaudeAPIBuilder.Tests.csproj
│       ├── Helpers/
│       │   └── TestFixture.cs          ← Loads .env, exposes ApiKey property
│       ├── RequestBuilderTests.cs
│       ├── MessageBuilderTests.cs
│       ├── ToolBuilderTests.cs
│       ├── ResponseParserTests.cs
│       ├── SchemaBuilderTests.cs
│       ├── HttpCallerTests.cs
│       └── IntegrationTests.cs         ← End-to-end tests (require API key)
│
└── docs/
    └── usage-guide.md                  ← Team-facing usage guide for OS developers
```

### 9.1 Running Tests

The project uses xUnit. Tests are organized by category:

**Run all tests:**
```bash
dotnet test ClaudeAPIBuilder.sln
```

**Run only unit tests (no API key required):**
```bash
dotnet test --filter "Category=Unit"
```

**Run only integration tests (requires API key in `.env`):**
```bash
dotnet test --filter "Category=Integration"
```

**Run tests for a specific file/class:**
```bash
dotnet test --filter "FullyQualifiedName~RequestBuilderTests"
```

Integration tests use `[SkippableFact]` from `Xunit.SkippableFact` and will skip automatically if `CLAUDE_API_KEY` is not set in the `.env` file. This means `dotnet test` always succeeds in CI environments that don't have the key — unit tests run, integration tests skip gracefully.

## 10. Implementation Phases

### Phase 1: Core (Simple Chat)
- C# actions: `NewRequest`, `SetSystemPrompt`, `AddUserMessage`, `AddAssistantMessage`, `CallClaudeAPI`, `GetResponseText`, `GetStopReason`, `GetUsage`
- OS actions: `Claude_SimpleChat`, `Claude_ChatWithHistory`
- Validates: end-to-end text chat works

### Phase 2: Tool Support
- C# actions: `AddTool`, `SetToolChoice`, `AddAssistantRawResponse`, `AddToolResult`, `HasToolUse`, `GetToolCallCount`, `GetToolCall`, `NewSchema`, `BuildSchemaProperty`
- OS actions: `Claude_GetToolCalls`, `Claude_SendRawRequest`, all builder wrappers
- Validates: agentic tool loop works

### Phase 3: Advanced Content
- C# actions: `AddUserImageMessage`, `AddUserDocumentMessage`, `BeginMessage`, `AppendTextBlock`, `AppendImageBlock`, `AppendDocumentBlock`, `EndMessage`
- Validates: vision and document analysis work

### Phase 4: Extended Features
- C# actions: `EnableThinking`, `DisableThinking`, `GetThinkingText`, `SetTemperature`, `SetTopP`, `SetTopK`, `AddStopSequence`
- OS actions: `Claude_ChatWithThinking`
- Validates: thinking mode and sampling parameters work

### Phase 5: Documentation & Hardening
- Team-facing usage guide
- Example tool schemas
- Error handling improvements
- Logging and debugging aids

## 11. API Reference

Base URL: `https://api.anthropic.com/v1/messages`

Required headers:
- `Content-Type: application/json`
- `x-api-key: <API_KEY>`
- `anthropic-version: 2023-06-01`

Full API documentation: https://platform.claude.com/docs/en/api/beta/messages/create

Key response fields:
- `content[]` — array of content blocks (text, tool_use, thinking)
- `stop_reason` — why the model stopped generating
- `usage.input_tokens` / `usage.output_tokens` — token counts
- `model` — model that processed the request
