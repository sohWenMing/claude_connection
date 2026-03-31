# ClaudeAPIBuilder — Integration Studio Action Definitions

This document lists every action in the `ClaudeAPIBuilder` extension. Use this as a reference when importing the compiled DLL into Integration Studio or when building the OutSystems module wrapper.

## Naming Conventions

The C# source code uses **clean method and parameter names** — no prefixes:

- **Method names:** Written as-is in C# (e.g., `NewRequest`, `AddUserMessage`).
- **Parameter names:** Written as-is in C# (e.g., `requestJSON`, `systemPrompt`).
- **No `Mss` or `ss` prefixes in the source.** When you import the compiled DLL into Integration Studio via "Import Actions from .NET Assembly," IS adds its own internal prefixes (`Mss` for methods, `ss` for parameters) in the generated wrapper code. You never write these prefixes yourself.

Each action below shows:
1. The **IS GUI name** — the action name as it appears in Integration Studio after import
2. The **parameters** — name, type, and direction (Input/Output) as shown in the IS GUI
3. The **C# signature** — the actual method signature in the source code (clean names, no prefixes)

---

## API Key Handling

The C# extension does **not** store the API key. The `CallClaudeAPI` action takes it as an explicit `Input` parameter every time.

The OutSystems module (`Claude_API`) handles key management:
- A **Site Property** called `Claude_APIKey` stores the key (set once in Service Center)
- Every high-level OS action (e.g., `Claude_SimpleChat`) reads the Site Property and passes it to the extension's `CallClaudeAPI`
- The builder wrapper `Claude_SendRawRequest` also reads the Site Property automatically
- For multi-tenant or override scenarios, the OS module can accept an optional `APIKeyOverride` parameter — if non-empty, it uses the override instead of the Site Property

This means:
- **Your team never passes the API key** — the OS module injects it
- **The extension remains stateless** — no static variables, no thread-safety concerns
- **The key stays in Service Center** — not hardcoded anywhere

---

## Action Index (27 actions total)

| # | Action Name | Category |
|---|-------------|----------|
| 1 | NewRequest | Request Config |
| 2 | SetSystemPrompt | Request Config |
| 3 | SetTemperature | Request Config |
| 4 | SetTopP | Request Config |
| 5 | SetTopK | Request Config |
| 6 | AddStopSequence | Request Config |
| 7 | EnableThinking | Request Config |
| 8 | DisableThinking | Request Config |
| 9 | AddUserMessage | Message Building |
| 10 | AddAssistantMessage | Message Building |
| 11 | AddUserImageMessage | Message Building |
| 12 | AddUserDocumentMessage | Message Building |
| 13 | BeginMessage | Multi-Block Message |
| 14 | AppendTextBlock | Multi-Block Message |
| 15 | AppendImageBlock | Multi-Block Message |
| 16 | AppendDocumentBlock | Multi-Block Message |
| 17 | EndMessage | Multi-Block Message |
| 18 | AddTool | Tool Definition |
| 19 | SetToolChoice | Tool Definition |
| 20 | AddAssistantRawResponse | Tool Loop |
| 21 | AddToolResult | Tool Loop |
| 22 | GetResponseText | Response Parsing |
| 23 | GetStopReason | Response Parsing |
| 24 | GetUsage | Response Parsing |
| 25 | HasToolUse | Response Parsing |
| 26 | GetToolCallCount | Response Parsing |
| 27 | GetToolCall | Response Parsing |
| 28 | GetThinkingText | Response Parsing |
| 29 | GetModel | Response Parsing |
| 30 | GetResponseId | Response Parsing |
| 31 | CallClaudeAPI | HTTP |
| 32 | NewSchema | Schema Helper |
| 33 | BuildSchemaProperty | Schema Helper |

---

## Detailed Action Definitions

---

### ACTION 1: NewRequest

**Category:** Request Configuration

**Purpose:** Creates a new empty request JSON with model and max_tokens set.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| Model | Text | Input | Yes | Model identifier, e.g. `"claude-sonnet-4-5"` |
| MaxTokens | Integer | Input | Yes | Maximum tokens to generate, e.g. `4096` |
| RequestJSON | Text | Output | — | The newly created request JSON string |

**C# signature:**
```csharp
public void NewRequest(string model, int maxTokens, out string requestJSON)
```

---

### ACTION 2: SetSystemPrompt

**Category:** Request Configuration

**Purpose:** Sets the system prompt on the request. Overwrites any previously set system prompt.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| SystemPrompt | Text | Input | Yes | System prompt text |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void SetSystemPrompt(string requestJSON, string systemPrompt, out string updatedRequestJSON)
```

---

### ACTION 3: SetTemperature

**Category:** Request Configuration

**Purpose:** Sets the temperature sampling parameter (0.0 to 1.0).

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| Temperature | Decimal | Input | Yes | Value between 0.0 and 1.0 |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void SetTemperature(string requestJSON, decimal temperature, out string updatedRequestJSON)
```

---

### ACTION 4: SetTopP

**Category:** Request Configuration

**Purpose:** Sets the nucleus sampling parameter.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| TopP | Decimal | Input | Yes | Nucleus sampling value |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void SetTopP(string requestJSON, decimal topP, out string updatedRequestJSON)
```

---

### ACTION 5: SetTopK

**Category:** Request Configuration

**Purpose:** Sets the top-k sampling parameter.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| TopK | Integer | Input | Yes | Top-k value |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void SetTopK(string requestJSON, int topK, out string updatedRequestJSON)
```

---

### ACTION 6: AddStopSequence

**Category:** Request Configuration

**Purpose:** Adds a custom stop sequence. Can be called multiple times to add multiple sequences.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| Sequence | Text | Input | Yes | Stop sequence string |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddStopSequence(string requestJSON, string sequence, out string updatedRequestJSON)
```

---

### ACTION 7: EnableThinking

**Category:** Request Configuration

**Purpose:** Enables Claude's extended thinking with a token budget. Budget must be >= 1024 and less than max_tokens.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| BudgetTokens | Integer | Input | Yes | Thinking budget (minimum 1024) |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void EnableThinking(string requestJSON, int budgetTokens, out string updatedRequestJSON)
```

---

### ACTION 8: DisableThinking

**Category:** Request Configuration

**Purpose:** Disables extended thinking (removes thinking configuration).

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void DisableThinking(string requestJSON, out string updatedRequestJSON)
```

---

### ACTION 9: AddUserMessage

**Category:** Message Building — Simple

**Purpose:** Appends a user message with simple text content.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| MessageText | Text | Input | Yes | The user's message text |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddUserMessage(string requestJSON, string messageText, out string updatedRequestJSON)
```

---

### ACTION 10: AddAssistantMessage

**Category:** Message Building — Simple

**Purpose:** Appends an assistant message with simple text content. Used for building conversation history.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| MessageText | Text | Input | Yes | The assistant's message text |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddAssistantMessage(string requestJSON, string messageText, out string updatedRequestJSON)
```

---

### ACTION 11: AddUserImageMessage

**Category:** Message Building — Simple

**Purpose:** Appends a user message containing both text and an inline base64 image.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| MessageText | Text | Input | Yes | Accompanying text (e.g. "What is in this image?") |
| Base64Data | Text | Input | Yes | Base64-encoded image data (no data URI prefix) |
| MediaType | Text | Input | Yes | `"image/jpeg"`, `"image/png"`, `"image/gif"`, or `"image/webp"` |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddUserImageMessage(string requestJSON, string messageText, string base64Data, string mediaType, out string updatedRequestJSON)
```

---

### ACTION 12: AddUserDocumentMessage

**Category:** Message Building — Simple

**Purpose:** Appends a user message containing both text and an inline base64 PDF document.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| MessageText | Text | Input | Yes | Accompanying text (e.g. "Summarize this document") |
| Base64Data | Text | Input | Yes | Base64-encoded PDF data |
| MediaType | Text | Input | Yes | `"application/pdf"` |
| Title | Text | Input | No | Optional document title |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddUserDocumentMessage(string requestJSON, string messageText, string base64Data, string mediaType, string title, out string updatedRequestJSON)
```

---

### ACTION 13: BeginMessage

**Category:** Multi-Block Message

**Purpose:** Starts a new message with a content array (for messages with multiple content blocks of different types). Must be followed by one or more Append*Block calls and closed with EndMessage.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| Role | Text | Input | Yes | `"user"` or `"assistant"` |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void BeginMessage(string requestJSON, string role, out string updatedRequestJSON)
```

**Implementation note:** This adds a new message object with an empty content array to the messages list and sets an internal marker (e.g., a `_building` flag in the JSON) so that Append*Block actions know which message to target. EndMessage removes the marker.

---

### ACTION 14: AppendTextBlock

**Category:** Multi-Block Message

**Purpose:** Appends a text content block to the message currently being built (started with BeginMessage).

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON (must have an open BeginMessage) |
| BlockText | Text | Input | Yes | Text content for this block |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AppendTextBlock(string requestJSON, string blockText, out string updatedRequestJSON)
```

---

### ACTION 15: AppendImageBlock

**Category:** Multi-Block Message

**Purpose:** Appends an image content block to the message currently being built.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON (must have an open BeginMessage) |
| Base64Data | Text | Input | Yes | Base64-encoded image data |
| MediaType | Text | Input | Yes | `"image/jpeg"`, `"image/png"`, `"image/gif"`, or `"image/webp"` |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AppendImageBlock(string requestJSON, string base64Data, string mediaType, out string updatedRequestJSON)
```

---

### ACTION 16: AppendDocumentBlock

**Category:** Multi-Block Message

**Purpose:** Appends a document (PDF) content block to the message currently being built.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON (must have an open BeginMessage) |
| Base64Data | Text | Input | Yes | Base64-encoded PDF data |
| MediaType | Text | Input | Yes | `"application/pdf"` |
| Title | Text | Input | No | Optional document title |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AppendDocumentBlock(string requestJSON, string base64Data, string mediaType, string title, out string updatedRequestJSON)
```

---

### ACTION 17: EndMessage

**Category:** Multi-Block Message

**Purpose:** Closes the message started with BeginMessage. Removes any internal building markers.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON (must have an open BeginMessage) |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void EndMessage(string requestJSON, out string updatedRequestJSON)
```

---

### ACTION 18: AddTool

**Category:** Tool Definition

**Purpose:** Registers a tool that Claude can invoke. Can be called multiple times to add multiple tools.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| ToolName | Text | Input | Yes | Tool name (e.g. `"get_weather"`) |
| ToolDescription | Text | Input | Yes | What the tool does (natural language) |
| InputSchemaJSON | Text | Input | Yes | JSON Schema for tool input (build with NewSchema/BuildSchemaProperty or raw JSON) |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddTool(string requestJSON, string toolName, string toolDescription, string inputSchemaJSON, out string updatedRequestJSON)
```

---

### ACTION 19: SetToolChoice

**Category:** Tool Definition

**Purpose:** Controls how Claude uses tools. Default is `"auto"`.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| ChoiceType | Text | Input | Yes | `"auto"`, `"any"`, `"tool"`, or `"none"` |
| ToolName | Text | Input | No | Required only when ChoiceType = `"tool"`. The specific tool name to force. |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void SetToolChoice(string requestJSON, string choiceType, string toolName, out string updatedRequestJSON)
```

---

### ACTION 20: AddAssistantRawResponse

**Category:** Tool Loop

**Purpose:** Takes Claude's raw API response and adds the full assistant turn back into the conversation. This preserves tool_use blocks in the content array, which is required for the tool result round-trip.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| RawResponseJSON | Text | Input | Yes | The full raw JSON response from CallClaudeAPI |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddAssistantRawResponse(string requestJSON, string rawResponseJSON, out string updatedRequestJSON)
```

---

### ACTION 21: AddToolResult

**Category:** Tool Loop

**Purpose:** Adds a tool_result content block as a user message. Must be called once for each tool_use block in Claude's response.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Current request JSON |
| ToolUseId | Text | Input | Yes | The `id` from the tool_use block (obtained via GetToolCall) |
| Content | Text | Input | Yes | The tool's result as a text string |
| IsError | Boolean | Input | Yes | `True` if the tool execution failed |
| UpdatedRequestJSON | Text | Output | — | Modified request JSON |

**C# signature:**
```csharp
public void AddToolResult(string requestJSON, string toolUseId, string content, bool isError, out string updatedRequestJSON)
```

---

### ACTION 22: GetResponseText

**Category:** Response Parsing

**Purpose:** Extracts and concatenates all text content blocks from the API response.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| ResponseText | Text | Output | — | All text blocks concatenated |

**C# signature:**
```csharp
public void GetResponseText(string responseJSON, out string responseText)
```

---

### ACTION 23: GetStopReason

**Category:** Response Parsing

**Purpose:** Returns the stop_reason from the API response.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| StopReason | Text | Output | — | `"end_turn"`, `"tool_use"`, `"max_tokens"`, or `"stop_sequence"` |

**C# signature:**
```csharp
public void GetStopReason(string responseJSON, out string stopReason)
```

---

### ACTION 24: GetUsage

**Category:** Response Parsing

**Purpose:** Extracts token usage counters from the API response.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| InputTokens | Integer | Output | — | Input tokens consumed |
| OutputTokens | Integer | Output | — | Output tokens generated |
| CacheCreationTokens | Integer | Output | — | Tokens used to create cache (0 if no caching) |
| CacheReadTokens | Integer | Output | — | Tokens read from cache (0 if no caching) |

**C# signature:**
```csharp
public void GetUsage(string responseJSON, out int inputTokens, out int outputTokens, out int cacheCreationTokens, out int cacheReadTokens)
```

---

### ACTION 25: HasToolUse

**Category:** Response Parsing

**Purpose:** Checks whether the API response contains any tool_use content blocks.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| Result | Boolean | Output | — | `True` if response has tool_use blocks |

**C# signature:**
```csharp
public void HasToolUse(string responseJSON, out bool result)
```

---

### ACTION 26: GetToolCallCount

**Category:** Response Parsing

**Purpose:** Counts the number of tool_use blocks in the API response.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| Count | Integer | Output | — | Number of tool_use blocks |

**C# signature:**
```csharp
public void GetToolCallCount(string responseJSON, out int count)
```

---

### ACTION 27: GetToolCall

**Category:** Response Parsing

**Purpose:** Extracts a specific tool call by zero-based index.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| Index | Integer | Input | Yes | Zero-based index of the tool call |
| ToolCallId | Text | Output | — | The tool_use `id` (needed for AddToolResult) |
| ToolName | Text | Output | — | The tool name that was invoked |
| InputJSON | Text | Output | — | The tool input as a JSON string |

**C# signature:**
```csharp
public void GetToolCall(string responseJSON, int index, out string toolCallId, out string toolName, out string inputJSON)
```

---

### ACTION 28: GetThinkingText

**Category:** Response Parsing

**Purpose:** Extracts and concatenates all thinking content blocks from the API response. Returns empty string if thinking was not enabled.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| ThinkingText | Text | Output | — | Content of thinking blocks |

**C# signature:**
```csharp
public void GetThinkingText(string responseJSON, out string thinkingText)
```

---

### ACTION 29: GetModel

**Category:** Response Parsing

**Purpose:** Returns the model identifier from the API response.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| Model | Text | Output | — | Model string, e.g. `"claude-sonnet-4-5-20250929"` |

**C# signature:**
```csharp
public void GetModel(string responseJSON, out string model)
```

---

### ACTION 30: GetResponseId

**Category:** Response Parsing

**Purpose:** Returns the unique message ID from the API response.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| ResponseJSON | Text | Input | Yes | Raw API response JSON |
| ResponseId | Text | Output | — | Message ID string |

**C# signature:**
```csharp
public void GetResponseId(string responseJSON, out string responseId)
```

---

### ACTION 31: CallClaudeAPI

**Category:** HTTP

**Purpose:** Sends the constructed request JSON to the Claude Messages API via HTTP POST. The API key is passed in explicitly (the OutSystems module reads it from a Site Property and passes it here).

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| RequestJSON | Text | Input | Yes | Complete request JSON (built by the builder actions) |
| APIKey | Text | Input | Yes | Anthropic API key (passed from OS Site Property) |
| BaseURL | Text | Input | Yes | API endpoint, e.g. `"https://api.anthropic.com/v1/messages"` |
| ResponseJSON | Text | Output | — | Raw API response body |
| StatusCode | Integer | Output | — | HTTP status code (200 = success) |
| ErrorMessage | Text | Output | — | Error description if call failed |

**C# signature:**
```csharp
public void CallClaudeAPI(string requestJSON, string apiKey, string baseURL, out string responseJSON, out int statusCode, out string errorMessage)
```

**Headers set internally:**
- `Content-Type: application/json`
- `x-api-key: {APIKey}`
- `anthropic-version: 2023-06-01`

---

### ACTION 32: NewSchema

**Category:** Schema Helper

**Purpose:** Creates an empty JSON Schema object. Starting point for building tool input schemas without writing raw JSON.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| SchemaJSON | Text | Output | — | Empty schema: `{"type":"object","properties":{},"required":[]}` |

**C# signature:**
```csharp
public void NewSchema(out string schemaJSON)
```

---

### ACTION 33: BuildSchemaProperty

**Category:** Schema Helper

**Purpose:** Adds a property to an existing schema. Call once per property. Sets the property as required if IsRequired = True.

**Parameters to define in IS:**

| Name | Type | Direction | Mandatory | Description |
|------|------|-----------|-----------|-------------|
| SchemaJSON | Text | Input | Yes | Current schema JSON (from NewSchema or previous BuildSchemaProperty) |
| PropertyName | Text | Input | Yes | Property name, e.g. `"city"` |
| PropertyType | Text | Input | Yes | `"string"`, `"number"`, `"integer"`, `"boolean"`, `"array"`, or `"object"` |
| PropertyDescription | Text | Input | No | Optional description for the property |
| IsRequired | Boolean | Input | Yes | `True` to add to required array |
| UpdatedSchemaJSON | Text | Output | — | Modified schema JSON |

**C# signature:**
```csharp
public void BuildSchemaProperty(string schemaJSON, string propertyName, string propertyType, string propertyDescription, bool isRequired, out string updatedSchemaJSON)
```

---

## Integration Studio Setup Checklist

### Step 1: Create the Extension
1. Open Integration Studio
2. File → New Extension
3. Name: `ClaudeAPIBuilder`
4. Set .NET target framework to match your O11 environment

### Step 2: Add NuGet Dependency
1. In Integration Studio, go to Resources
2. Right-click → Add Resource
3. Browse to `Newtonsoft.Json.dll` (download from NuGet if needed: https://www.nuget.org/packages/Newtonsoft.Json)
4. Set **Deploy to Target Directory** = `Yes`

### Step 3: Import from .NET Assembly
1. Build the class library first: run `dotnet build` from the workspace root (output DLL: `src/ClaudeAPIBuilder/bin/Debug/netstandard2.0/ClaudeAPIBuilder.dll`)
2. In Integration Studio, go to the **Actions** tree
3. Right-click → **Import Actions from .NET Assembly**
4. Browse to the compiled DLL (`ClaudeAPIBuilder.dll`)
5. IS presents a list of all public methods found in the assembly. Select all 33 methods.
6. IS auto-creates each action with the correct name, input/output parameters, types, and directions. No manual action definition is needed.
7. Verify the created actions match the parameter tables in this document

### Step 4: Verify and Publish
1. In Integration Studio, click **Verify** (validates the imported actions)
2. Fix any issues if needed
3. Click **1-Click Publish**

### Step 5: Build the OutSystems Module
1. Open Service Studio
2. Create a new module: `Claude_API`
3. Add dependency on `ClaudeAPIBuilder` extension
4. Create the Site Properties (see ARCHITECTURE.md Section 6.1)
5. Create the Structures (see ARCHITECTURE.md Section 6.2)
6. Build the high-level Server Actions (see ARCHITECTURE.md Section 6.3)
7. Build the builder wrapper Server Actions (see ARCHITECTURE.md Section 6.4)
8. Publish

---

## Quick Reference: How the API Key Flows

```
┌──────────────────────────────────────────────────────┐
│ Service Center                                        │
│   Site Property: Claude_APIKey = "sk-ant-..."         │
└──────────────┬───────────────────────────────────────┘
               │ read by
               ▼
┌──────────────────────────────────────────────────────┐
│ OutSystems Module: Claude_API                         │
│                                                       │
│   Claude_SimpleChat(SystemPrompt, UserMessage, ...)   │
│     │                                                 │
│     │  apiKey = Site.Claude_APIKey                     │
│     │  baseUrl = Site.Claude_BaseURL                   │
│     │                                                 │
│     ▼                                                 │
│   CallClaudeAPI(requestJSON, apiKey, baseUrl)         │
└──────────────┬───────────────────────────────────────┘
               │ passes to
               ▼
┌──────────────────────────────────────────────────────┐
│ C# Extension: ClaudeAPIBuilder                        │
│                                                       │
│   CallClaudeAPI(requestJSON, apiKey, baseURL)          │
│     → sets x-api-key header                           │
│     → POSTs to Claude API                             │
│     → returns response                                │
└──────────────────────────────────────────────────────┘
```

Your team never touches the API key. They call `Claude_SimpleChat` or `Claude_SendRawRequest` and the module handles it.
