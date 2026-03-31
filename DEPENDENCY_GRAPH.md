# ClaudeAPIBuilder — Dependency Graph

All 33 C# extension functions, ordered by implementation tier.

| # | Function | File | Tier | Depends On | Status | Tested |
|---|----------|------|------|------------|--------|--------|
| 1 | NewRequest | src/ClaudeAPIBuilder/RequestBuilder.cs | 0 | (none) | done | yes |
| 2 | NewSchema | src/ClaudeAPIBuilder/SchemaBuilder.cs | 0 | (none) | done | yes |
| 3 | AddAssistantMessage | src/ClaudeAPIBuilder/MessageBuilder.cs | 1 | NewRequest | done | yes |
| 4 | AddStopSequence | src/ClaudeAPIBuilder/RequestBuilder.cs | 1 | NewRequest | done | yes |
| 5 | AddTool | src/ClaudeAPIBuilder/ToolBuilder.cs | 1 | NewRequest, NewSchema | done | yes |
| 6 | AddUserDocumentMessage | src/ClaudeAPIBuilder/MessageBuilder.cs | 1 | NewRequest | done | yes |
| 7 | AddUserImageMessage | src/ClaudeAPIBuilder/MessageBuilder.cs | 1 | NewRequest | done | yes |
| 8 | AddUserMessage | src/ClaudeAPIBuilder/MessageBuilder.cs | 1 | NewRequest | done | yes |
| 9 | BeginMessage | src/ClaudeAPIBuilder/MessageBuilder.cs | 1 | NewRequest | done | yes |
| 10 | BuildSchemaProperty | src/ClaudeAPIBuilder/SchemaBuilder.cs | 1 | NewSchema | done | yes |
| 11 | DisableThinking | src/ClaudeAPIBuilder/RequestBuilder.cs | 1 | NewRequest | done | yes |
| 12 | EnableThinking | src/ClaudeAPIBuilder/RequestBuilder.cs | 1 | NewRequest | done | yes |
| 13 | SetSystemPrompt | src/ClaudeAPIBuilder/RequestBuilder.cs | 1 | NewRequest | done | yes |
| 14 | SetTemperature | src/ClaudeAPIBuilder/RequestBuilder.cs | 1 | NewRequest | done | yes |
| 15 | SetToolChoice | src/ClaudeAPIBuilder/ToolBuilder.cs | 1 | NewRequest | done | yes |
| 16 | SetTopK | src/ClaudeAPIBuilder/RequestBuilder.cs | 1 | NewRequest | done | yes |
| 17 | SetTopP | src/ClaudeAPIBuilder/RequestBuilder.cs | 1 | NewRequest | done | yes |
| 18 | AppendDocumentBlock | src/ClaudeAPIBuilder/MessageBuilder.cs | 2 | BeginMessage | done | yes |
| 19 | AppendImageBlock | src/ClaudeAPIBuilder/MessageBuilder.cs | 2 | BeginMessage | done | yes |
| 20 | AppendTextBlock | src/ClaudeAPIBuilder/MessageBuilder.cs | 2 | BeginMessage | done | yes |
| 21 | EndMessage | src/ClaudeAPIBuilder/MessageBuilder.cs | 2 | BeginMessage | done | yes |
| 22 | GetModel | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 23 | GetResponseId | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 24 | GetResponseText | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 25 | GetStopReason | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 26 | GetThinkingText | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 27 | GetToolCall | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 28 | GetToolCallCount | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 29 | GetUsage | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 30 | HasToolUse | src/ClaudeAPIBuilder/ResponseParser.cs | 3 | (none) | done | yes |
| 31 | AddAssistantRawResponse | src/ClaudeAPIBuilder/ToolBuilder.cs | 4 | NewRequest, AddUserMessage, GetToolCall | done | yes |
| 32 | AddToolResult | src/ClaudeAPIBuilder/ToolBuilder.cs | 4 | NewRequest, AddUserMessage, GetToolCall | done | yes |
| 33 | CallClaudeAPI | src/ClaudeAPIBuilder/HttpCaller.cs | 5 | NewRequest, AddUserMessage (+ API key) | done | yes |

## Tier Summary

| Tier | Count | Description |
|------|-------|-------------|
| 0 | 2 | No input dependencies — create initial JSON objects |
| 1 | 15 | Need RequestJSON from NewRequest or SchemaJSON from NewSchema |
| 2 | 4 | Depend on BeginMessage (multi-block message content blocks) |
| 3 | 9 | Response parsers — no code deps, logically follow builders |
| 4 | 2 | Tool loop — depend on builders + parsers for meaningful tests |
| 5 | 1 | HTTP action — integration tests need API key |
| **Total** | **33** | |

## File Summary

| File | Function Count |
|------|---------------|
| src/ClaudeAPIBuilder/RequestBuilder.cs | 8 |
| src/ClaudeAPIBuilder/MessageBuilder.cs | 9 |
| src/ClaudeAPIBuilder/ToolBuilder.cs | 4 |
| src/ClaudeAPIBuilder/ResponseParser.cs | 9 |
| src/ClaudeAPIBuilder/HttpCaller.cs | 1 |
| src/ClaudeAPIBuilder/SchemaBuilder.cs | 2 |
| **Total** | **33** |
