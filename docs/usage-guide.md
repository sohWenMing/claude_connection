# Claude API Library — Usage Guide for OutSystems Developers

Welcome! This guide is written for OutSystems developers working in Service Studio. You do not need to know C# or understand how APIs work under the hood. Everything here uses the same drag-and-drop Server Actions you are used to.

---

## Table of Contents

1. [What This Library Does](#1-what-this-library-does)
2. [Setting Up](#2-setting-up)
3. [Quick Start: Simple Chat](#3-quick-start-simple-chat)
4. [Having a Conversation](#4-having-a-conversation)
5. [Using Extended Thinking](#5-using-extended-thinking)
6. [Advanced: Building Custom Requests](#6-advanced-building-custom-requests)
7. [Advanced: Tool Use](#7-advanced-tool-use)
8. [Advanced: Images and Documents](#8-advanced-images-and-documents)
9. [Troubleshooting](#9-troubleshooting)
10. [Reference: All Available Actions](#10-reference-all-available-actions)

---

## 1. What This Library Does

This library lets your OutSystems applications talk to **Claude** — an AI assistant made by Anthropic. Think of it like giving your application the ability to have a conversation with a very smart colleague who can answer questions, analyze documents, write content, and even use tools you define.

Here is what you can do with it:

- **Ask Claude a question** and get a text answer back — like a chatbot
- **Have a multi-turn conversation** where Claude remembers what was said earlier
- **Ask Claude to think step-by-step** before answering (great for complex reasoning)
- **Send Claude an image or PDF** and ask questions about it
- **Give Claude tools** (like "look up the weather" or "search the database") and let it decide when to use them

All of this works through normal **Server Actions** that you drag onto your flow in Service Studio. You pass in Text values, and you get back a **Structure** with the result. No REST endpoints to configure, no JSON to write by hand.

---

## 2. Setting Up

### Step 1: Add the Dependency

1. Open your application module in **Service Studio**
2. Open the **Manage Dependencies** window (Ctrl+Q)
3. Search for **Claude_API**
4. Check the box next to it — this adds the module as a dependency
5. Select all the **Server Actions** and **Structures** you want to use (or select them all)
6. Click **Apply**

You will now see the Claude_API actions in your action toolbox under **Logic → Server Actions → Claude_API**.

### Step 2: Set Your API Key

The library needs an API key from Anthropic to talk to Claude. This key is stored as a **Site Property** — not hardcoded anywhere in your application.

1. Go to **Service Center** (your environment's management console)
2. Navigate to **Factory → Modules → Claude_API**
3. Open the **Site Properties** tab
4. Find **Claude_APIKey**
5. Paste your Anthropic API key (it starts with `sk-ant-...`)
6. Click **Apply**

That's it. Every action in the library automatically picks up this key. Your team never needs to see or handle it.

> **Where do I get an API key?** Your team lead or project manager should have one from Anthropic. If not, you can sign up at [console.anthropic.com](https://console.anthropic.com).

### Other Site Properties (optional)

These have sensible defaults. You only need to change them if you have a specific reason:

| Site Property | Default | What It Controls |
|---------------|---------|------------------|
| Claude_DefaultModel | `claude-sonnet-4-5` | Which Claude model to use |
| Claude_DefaultMaxTokens | `4096` | Maximum length of Claude's reply |
| Claude_BaseURL | `https://api.anthropic.com/v1/messages` | API endpoint (don't change this unless told to) |
| Claude_DefaultThinkingBudget | `0` | Extended thinking token budget (0 = off) |

---

## 3. Quick Start: Simple Chat

This is the fastest way to get started. One Server Action does everything.

### Step by Step

1. Open your Server Action flow in Service Studio
2. Drag **Claude_SimpleChat** from the action toolbox onto your flow
3. Wire up the inputs:

| Input | What to Put | Example |
|-------|-------------|---------|
| **SystemPrompt** | Tell Claude what role to play. Think of this as the "job description" you give Claude before the conversation starts. | `"You are a helpful customer service assistant for an insurance company."` |
| **UserMessage** | The actual question or request from your user. | `"What does my policy cover for water damage?"` |
| **Model** | Leave empty `""` to use the default. Only fill this if you need a specific model. | `""` |
| **MaxTokens** | Set to `0` to use the default (4096). Higher = longer possible replies. | `0` |

4. The action returns a **Claude_Response** Structure. Wire up the output:

| Output Attribute | What It Contains |
|------------------|------------------|
| **Success** | `True` if everything worked, `False` if there was an error |
| **ResponseText** | Claude's reply as plain text |
| **ErrorMessage** | If Success is False, this tells you what went wrong |

### Example Flow

```
Start
  ↓
Claude_SimpleChat
  SystemPrompt: "You are a friendly assistant."
  UserMessage: UserInput.Text
  Model: ""
  MaxTokens: 0
  ↓
If Claude_SimpleChat.Response.Success
  ↓ Yes                          ↓ No
  Assign                         Assign
  AnswerText =                   ErrorText =
  Response.ResponseText          Response.ErrorMessage
  ↓                              ↓
End                              End
```

That's it! You now have a working AI chat in your OutSystems application.

---

## 4. Having a Conversation

`Claude_SimpleChat` only sends one message at a time. If you want Claude to remember previous messages in a conversation (like a chat window), use **Claude_ChatWithHistory**.

### How It Works

Think of a conversation like a script for a play. You give Claude the full script of everything said so far, and Claude writes the next line.

### Step by Step

1. Create a **Local Variable** of type **Claude_MessageItem List** — call it `MessageHistory`
2. Every time the user sends a message, **append** a new item to the list:
   - Set `Role` to `"user"`
   - Set `Content` to whatever the user typed
3. Call **Claude_ChatWithHistory** with the full list
4. After getting a response, **append** Claude's reply to the same list:
   - Set `Role` to `"assistant"`
   - Set `Content` to `Response.ResponseText`
5. Repeat from step 2 for the next user message

### Inputs

| Input | What to Put |
|-------|-------------|
| **SystemPrompt** | Same as SimpleChat — Claude's role/personality |
| **MessageHistory** | Your `Claude_MessageItem List` with all previous messages |
| **Model** | `""` for default |
| **MaxTokens** | `0` for default |

### Example Flow (inside a loop or screen action)

```
// User sends a new message
ListAppend(MessageHistory, {Role: "user", Content: UserInput.Text})
  ↓
Claude_ChatWithHistory
  SystemPrompt: "You are a helpful assistant. You remember the full conversation."
  MessageHistory: MessageHistory
  Model: ""
  MaxTokens: 0
  ↓
If Response.Success
  ↓
  // Add Claude's reply to the history so it remembers next time
  ListAppend(MessageHistory, {Role: "assistant", Content: Response.ResponseText})
  ↓
  // Display Response.ResponseText to the user
```

> **Tip:** The conversation history can get long. Each message uses tokens, and there is a limit. For very long conversations, consider trimming older messages from the beginning of the list.

---

## 5. Using Extended Thinking

Sometimes you want Claude to "think out loud" before answering — like asking a colleague to show their work on a math problem. Extended thinking tells Claude to reason through the problem step-by-step before giving a final answer.

This is useful for:
- Complex calculations or logic
- Multi-step reasoning
- Problems where you want to verify Claude's thought process

### Step by Step

1. Drag **Claude_ChatWithThinking** onto your flow
2. Wire up the inputs:

| Input | What to Put |
|-------|-------------|
| **SystemPrompt** | Claude's role, e.g. `"You are a financial analyst. Show your reasoning."` |
| **UserMessage** | The question requiring deep reasoning |
| **ThinkingBudget** | How many tokens Claude can use for thinking. Minimum `1024`. More budget = deeper reasoning. Try `4096` to start. |
| **Model** | `""` for default |
| **MaxTokens** | Should be higher than normal to leave room for thinking. Try `8192` or `16384`. |

3. Use the output:

| Output Attribute | What It Contains |
|------------------|------------------|
| **ResponseText** | Claude's polished final answer |
| **ThinkingText** | Claude's internal reasoning (the "work shown") |

### Example

```
Claude_ChatWithThinking
  SystemPrompt: "You are a math tutor."
  UserMessage: "A train leaves Station A at 60 km/h. Another train leaves Station B..."
  ThinkingBudget: 4096
  Model: ""
  MaxTokens: 16384
  ↓
// Response.ThinkingText → Claude's step-by-step working
// Response.ResponseText → The final clean answer
```

> **Note:** Extended thinking uses more tokens (and therefore costs more). Only use it when the quality of reasoning matters.

---

## 6. Advanced: Building Custom Requests

The three high-level actions (`Claude_SimpleChat`, `Claude_ChatWithHistory`, `Claude_ChatWithThinking`) cover most use cases. But if you need more control — for example, setting the temperature, adding stop sequences, or combining features — you can build a request step by step using the **builder actions**.

Think of it like ordering at a restaurant. The high-level actions are like combo meals — everything included. The builder pattern is like ordering a la carte — you pick exactly what you want.

### The Pattern

Every builder action takes a **Text** variable called `RequestJSON` as input and gives back an updated `RequestJSON` as output. You chain them together like links in a chain:

```
Claude_NewRequest → Claude_SetSystem → Claude_AddUserMessage → Claude_SendRawRequest
```

### Step by Step

1. **Start** with `Claude_NewRequest` — this creates the base request

| Input | What to Put |
|-------|-------------|
| **Model** | `"claude-sonnet-4-5"` or `""` for default |
| **MaxTokens** | `4096` or `0` for default |

Output: `RequestJSON` (a Text variable — save it to a local variable)

2. **Set the system prompt** with `Claude_SetSystem`

| Input | What to Put |
|-------|-------------|
| **RequestJSON** | The Text variable from step 1 |
| **SystemPrompt** | Your system prompt |

Output: Updated `RequestJSON` (assign it back to the same variable)

3. **Add a user message** with `Claude_AddUserMessage`

| Input | What to Put |
|-------|-------------|
| **RequestJSON** | The Text variable from step 2 |
| **Text** | The user's message |

Output: Updated `RequestJSON`

4. **(Optional)** Set temperature, top-p, stop sequences, etc. using the corresponding actions

5. **Send it** with `Claude_SendRawRequest`

| Input | What to Put |
|-------|-------------|
| **RequestJSON** | The final Text variable |

Output: `Claude_Response` — same Structure as SimpleChat

### Example: Chat with Custom Temperature

```
RequestJSON = Claude_NewRequest("claude-sonnet-4-5", 4096)
RequestJSON = Claude_SetSystem(RequestJSON, "You are a creative story writer.")
RequestJSON = Claude_SetTemperature(RequestJSON, 0.9)     // Higher = more creative
RequestJSON = Claude_AddUserMessage(RequestJSON, "Write a short story about a robot who learns to paint.")
Response = Claude_SendRawRequest(RequestJSON)
```

> **Tip:** You can inspect the `RequestJSON` variable at any point during debugging to see exactly what is being sent to Claude. It is just a Text value.

---

## 7. Advanced: Tool Use

Tool use is the most powerful feature. It lets Claude **call functions that you define**. For example, you could let Claude:

- Look up a customer record in your database
- Check the weather via an external API
- Calculate a quote based on business rules
- Search your knowledge base

Claude does not run these tools directly. Instead, Claude says "I want to call tool X with these inputs," your OutSystems logic runs the tool, and you send the result back to Claude. Claude then uses the result to form its final answer.

Think of it like delegating: Claude is the manager who decides what information is needed, and your Server Actions are the employees who go fetch it.

### Overview of the Flow

```
1. Build request with tools defined
2. Send to Claude
3. Claude says "I need to use tool X"     ← this is a loop
4. You run tool X and get a result          ←
5. Send the result back to Claude           ←
6. Claude either asks for more tools (→ step 3) or gives a final answer
```

### Step by Step

#### Step A: Define Your Tool

A "tool" is just a name, a description, and a list of what inputs it expects. You build this using `Claude_NewSchema` and `Claude_BuildSchemaProperty`.

```
// Create an empty schema
SchemaJSON = Claude_NewSchema()

// Add properties one at a time
SchemaJSON = Claude_BuildSchemaProperty(SchemaJSON, "customer_id", "string", "The customer ID to look up", True)
SchemaJSON = Claude_BuildSchemaProperty(SchemaJSON, "include_history", "boolean", "Whether to include transaction history", False)
```

The `True`/`False` at the end means whether the input is required.

Available property types: `"string"`, `"number"`, `"integer"`, `"boolean"`, `"array"`, `"object"`

#### Step B: Build the Request

```
RequestJSON = Claude_NewRequest("claude-sonnet-4-5", 4096)
RequestJSON = Claude_SetSystem(RequestJSON, "You are a customer service assistant. Use the tools available to you to look up customer information.")
RequestJSON = Claude_AddUserMessage(RequestJSON, "Can you check the account status for customer C-1234?")

// Register the tool
RequestJSON = Claude_AddTool(RequestJSON, "lookup_customer", "Looks up a customer record by ID", SchemaJSON)
```

You can register multiple tools by calling `Claude_AddTool` more than once.

#### Step C: The Tool Loop

```
// First call to Claude
Response = Claude_SendRawRequest(RequestJSON)

// Loop while Claude wants to use tools
While Response.HasToolCalls = True

    // Get the list of tool calls Claude wants to make
    ToolCalls = Claude_GetToolCalls(Response.RawResponseJSON)

    // Add Claude's response to the conversation (important — don't skip this!)
    RequestJSON = Claude_AddAssistantRawResponse(RequestJSON, Response.RawResponseJSON)

    // Process each tool call
    For Each toolCall in ToolCalls

        If toolCall.Name = "lookup_customer"
            // YOUR logic — call your own Server Action, query the database, etc.
            result = YourAction_LookupCustomer(toolCall.InputJSON)
            RequestJSON = Claude_AddToolResult(RequestJSON, toolCall.Id, result, False)
        End If

        // Add more If blocks for other tools...

    End For

    // Send everything back to Claude
    Response = Claude_SendRawRequest(RequestJSON)

End While

// Claude is done — get the final answer
FinalAnswer = Response.ResponseText
```

#### Important Details

- **Claude_AddAssistantRawResponse** must be called before adding tool results. It puts Claude's own words back into the conversation so Claude can see what it asked for.
- **Claude_AddToolResult** takes four inputs:
  - `RequestJSON` — the ongoing conversation
  - `ToolUseId` — the `Id` from the tool call (this is how Claude matches results to requests)
  - `Content` — the result as text
  - `IsError` — set to `True` if your tool failed, `False` if it succeeded
- The **While loop** handles cases where Claude needs to call multiple tools in sequence

---

## 8. Advanced: Images and Documents

You can send images and PDFs to Claude and ask questions about them.

### Sending an Image

Use the builder pattern with `Claude_AddUserImageMessage`:

```
RequestJSON = Claude_NewRequest("claude-sonnet-4-5", 4096)
RequestJSON = Claude_SetSystem(RequestJSON, "You are an image analyst.")
RequestJSON = Claude_AddUserImageMessage(
    RequestJSON,
    "What do you see in this image? Describe it in detail.",
    Base64ImageData,
    "image/png"
)
Response = Claude_SendRawRequest(RequestJSON)
```

| Input | What to Put |
|-------|-------------|
| **RequestJSON** | Your request being built |
| **Text** | Your question about the image |
| **Base64Data** | The image converted to Base64 text. In OutSystems, use `BinaryToBase64` on the image binary data. Do **not** include the `data:image/png;base64,` prefix — just the raw Base64 string. |
| **MediaType** | `"image/jpeg"`, `"image/png"`, `"image/gif"`, or `"image/webp"` |

### Sending a PDF Document

Use `Claude_AddUserDocumentMessage`:

```
RequestJSON = Claude_NewRequest("claude-sonnet-4-5", 4096)
RequestJSON = Claude_SetSystem(RequestJSON, "You are a document analyst.")
RequestJSON = Claude_AddUserDocumentMessage(
    RequestJSON,
    "Summarize the key points of this document.",
    Base64PdfData,
    "application/pdf",
    "Quarterly Report Q3 2025"
)
Response = Claude_SendRawRequest(RequestJSON)
```

The **Title** input is optional but helpful — it gives Claude context about what the document is.

### Sending Multiple Items in One Message

If you need to send multiple images, or an image with a document, use the **multi-block** actions:

```
RequestJSON = Claude_NewRequest("claude-sonnet-4-5", 4096)
RequestJSON = Claude_BeginMessage(RequestJSON, "user")
RequestJSON = Claude_AppendTextBlock(RequestJSON, "Compare these two floor plans.")
RequestJSON = Claude_AppendImageBlock(RequestJSON, FloorPlan1Base64, "image/png")
RequestJSON = Claude_AppendImageBlock(RequestJSON, FloorPlan2Base64, "image/png")
RequestJSON = Claude_EndMessage(RequestJSON)
Response = Claude_SendRawRequest(RequestJSON)
```

Always call `Claude_BeginMessage` first, then your `Append*Block` calls, then `Claude_EndMessage` to close it.

---

## 9. Troubleshooting

### Common Errors

| What You See | What It Means | How to Fix |
|--------------|---------------|------------|
| **Success = False, StatusCode = 401** | Your API key is invalid or missing | Go to Service Center → Claude_API module → Site Properties → check that `Claude_APIKey` is set correctly. The key should start with `sk-ant-`. |
| **Success = False, StatusCode = 400** | The request was malformed | Check your inputs. Common causes: empty UserMessage, invalid MediaType, or ThinkingBudget below 1024. |
| **Success = False, StatusCode = 429** | You are sending too many requests (rate limited) | Wait a moment and try again. If this happens often, contact your team lead about rate limits on your API plan. |
| **Success = False, StatusCode = 500** | Something went wrong on Anthropic's side | Retry after a few seconds. If it persists, check [status.anthropic.com](https://status.anthropic.com). |
| **Success = False, StatusCode = 0** | The request never reached the server | Check your network connection. The server at `api.anthropic.com` might be blocked by a firewall. Also check that `Claude_BaseURL` is set correctly in Site Properties. |
| **ResponseText is empty** | Claude returned no text content | Check `StopReason`. If it is `"max_tokens"`, Claude ran out of space — increase `MaxTokens`. If it is `"tool_use"`, Claude wants to use a tool and hasn't given a text reply yet. |
| **Timeout** | The request took too long | Claude can take up to 60 seconds for complex requests. If you are sending large images or documents, this is normal. Consider increasing your Server Action timeout in Service Studio. |

### Debugging Tips

- **Inspect RequestJSON:** During debugging in Service Studio, look at the `RequestJSON` variable at any point in your flow. It is just a Text value containing everything that will be sent to Claude. You can copy it and paste it into a JSON viewer to inspect it.
- **Check RawResponseJSON:** The `Response.RawResponseJSON` attribute contains Claude's complete reply. Useful when something unexpected happens.
- **Start simple:** Get `Claude_SimpleChat` working first before trying tool use or images.
- **Test your API key:** The quickest test is a simple `Claude_SimpleChat` with `"Say hello"` as the UserMessage. If that works, your key and setup are correct.

---

## 10. Reference: All Available Actions

### High-Level Actions (Start Here)

These are the ones most developers will use day-to-day.

| Action | What It Does | When to Use It |
|--------|-------------|----------------|
| **Claude_SimpleChat** | Sends a single message to Claude and gets a reply | Simple Q&A, one-off tasks, chatbot responses |
| **Claude_ChatWithHistory** | Sends a full conversation history and gets the next reply | Multi-turn chat windows, conversations with context |
| **Claude_ChatWithThinking** | Like SimpleChat but Claude shows its reasoning | Complex reasoning, math, analysis, debugging |
| **Claude_GetToolCalls** | Extracts tool calls from a response | Inside the tool use loop (see Section 7) |
| **Claude_SendRawRequest** | Sends a manually-built request and gets a response | When using builder actions instead of the high-level ones |

### Builder Actions (Advanced)

Use these when the high-level actions don't cover your use case.

| Action | What It Does | When to Use It |
|--------|-------------|----------------|
| **Claude_NewRequest** | Creates a new empty request | First step in any builder pattern flow |
| **Claude_SetSystem** | Sets the system prompt | Giving Claude a role or personality |
| **Claude_AddUserMessage** | Adds a user message | Adding what the user said |
| **Claude_AddAssistantMessage** | Adds an assistant message | Building conversation history manually |
| **Claude_SetTemperature** | Sets creativity level (0.0 to 1.0) | Lower = more predictable, higher = more creative |
| **Claude_SetTopP** | Sets nucleus sampling | Fine-tuning response randomness (advanced) |
| **Claude_SetTopK** | Sets top-k sampling | Fine-tuning response randomness (advanced) |
| **Claude_AddStopSequence** | Adds a stop sequence | Making Claude stop at a specific string |
| **Claude_EnableThinking** | Turns on extended thinking | When you want step-by-step reasoning |
| **Claude_DisableThinking** | Turns off extended thinking | Reverting a request to normal mode |

### Image & Document Actions

| Action | What It Does | When to Use It |
|--------|-------------|----------------|
| **Claude_AddUserImageMessage** | Adds a message with text + an image | Asking Claude about a single image |
| **Claude_AddUserDocumentMessage** | Adds a message with text + a PDF | Asking Claude about a single document |
| **Claude_BeginMessage** | Starts a multi-block message | When you need to send multiple images/docs in one message |
| **Claude_AppendTextBlock** | Adds a text block to the current message | Inside a BeginMessage/EndMessage pair |
| **Claude_AppendImageBlock** | Adds an image block to the current message | Inside a BeginMessage/EndMessage pair |
| **Claude_AppendDocumentBlock** | Adds a document block to the current message | Inside a BeginMessage/EndMessage pair |
| **Claude_EndMessage** | Closes the multi-block message | Must call this after BeginMessage and your Append calls |

### Tool Use Actions

| Action | What It Does | When to Use It |
|--------|-------------|----------------|
| **Claude_AddTool** | Registers a tool Claude can use | Defining what tools are available |
| **Claude_SetToolChoice** | Controls whether Claude must/can/cannot use tools | Forcing or preventing tool use |
| **Claude_NewSchema** | Creates an empty tool input schema | First step in defining tool parameters |
| **Claude_BuildSchemaProperty** | Adds a property to a tool schema | Defining each input the tool accepts |
| **Claude_AddAssistantRawResponse** | Puts Claude's response back into the conversation | Inside the tool loop, before adding results |
| **Claude_AddToolResult** | Sends a tool's result back to Claude | Inside the tool loop, after running the tool |
