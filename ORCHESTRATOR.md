# ClaudeAPIBuilder — Orchestrator Instructions

This document gives a fresh orchestrator agent everything it needs to coordinate the build of the ClaudeAPIBuilder .NET class library. Read this document fully before taking any action.

## Project Summary

We are building a C# class library (`ClaudeAPIBuilder`) that wraps the Claude Messages API into 33 simple functions. The compiled DLL will be imported into OutSystems 11 Integration Studio via its "Import Actions from .NET Assembly" feature, which auto-creates all actions from the public methods.

## Workspace Layout (existing files)

```
claude_connection/
├── ARCHITECTURE.md                 ← Full architecture & design reference (33 actions, C# patterns, OS module spec)
├── INTEGRATION_STUDIO_ACTIONS.md   ← Detailed action definitions with parameter tables and signatures
├── ORCHESTRATOR.md                 ← THIS FILE — orchestration instructions
├── .env.example                    ← Template for API key (CLAUDE_API_KEY=sk-ant-api03-your-key-here)
├── .env                            ← User's actual API key (NEVER read this file — see security rule)
├── .gitignore                      ← Ignores .env, bin/, obj/, etc.
└── .cursor/
    └── rules/
        └── env-security.mdc        ← ALWAYS-APPLY rule: never read .env directly
```

## Critical Rules

1. **NEVER read `.env` directly.** A Cursor rule at `.cursor/rules/env-security.mdc` enforces this. Code must load credentials at runtime via `DotNetEnv.Env.Load()` + `Environment.GetEnvironmentVariable("CLAUDE_API_KEY")`. Only `.env.example` may be read/edited.

2. **Sequential subagents only.** No parallel execution. Quality over speed.

3. **One function at a time.** Each function must be implemented, tested, and verified before moving to the next.

4. **Track progress in `DEPENDENCY_GRAPH.md`.** Every subagent reads this file to know where to start, and updates it when done.

## .NET Environment

- SDK installed: .NET 9.0.311
- Class library target: `netstandard2.0` (OutSystems 11 compatibility)
- Test project target: `net9.0`
- NuGet packages: `Newtonsoft.Json`, `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `DotNetEnv`, `Xunit.SkippableFact`

## C# Conventions

All 33 functions are public instance methods on a single `partial class ClaudeAPIBuilder` (namespace: `ClaudeAPIBuilder`), split across files:

| File | Functions |
|------|-----------|
| `src/ClaudeAPIBuilder/RequestBuilder.cs` | NewRequest, SetSystemPrompt, SetTemperature, SetTopP, SetTopK, AddStopSequence, EnableThinking, DisableThinking |
| `src/ClaudeAPIBuilder/MessageBuilder.cs` | AddUserMessage, AddAssistantMessage, AddUserImageMessage, AddUserDocumentMessage, BeginMessage, AppendTextBlock, AppendImageBlock, AppendDocumentBlock, EndMessage |
| `src/ClaudeAPIBuilder/ToolBuilder.cs` | AddTool, SetToolChoice, AddAssistantRawResponse, AddToolResult |
| `src/ClaudeAPIBuilder/ResponseParser.cs` | GetResponseText, GetStopReason, GetUsage, HasToolUse, GetToolCallCount, GetToolCall, GetThinkingText, GetModel, GetResponseId |
| `src/ClaudeAPIBuilder/HttpCaller.cs` | CallClaudeAPI |
| `src/ClaudeAPIBuilder/SchemaBuilder.cs` | NewSchema, BuildSchemaProperty |

Method signature pattern (clean names, no `Mss`/`ss` prefixes):

```csharp
public void NewRequest(string model, int maxTokens, out string requestJSON)
public void SetSystemPrompt(string requestJSON, string systemPrompt, out string updatedRequestJSON)
```

---

## The 4 Phases

### PHASE 1: Dependency Graph + Scaffold

Launch one `generalPurpose` subagent with this prompt:

```
You are building the foundation for the ClaudeAPIBuilder .NET project.

WORKSPACE: c:\Users\SohWenMing\workspace\claude_connection

Do these tasks in order:

TASK 1 — DEPENDENCY GRAPH
Read ARCHITECTURE.md (sections 4.1–4.8) and INTEGRATION_STUDIO_ACTIONS.md.
Analyze all 33 functions and their dependencies.
Create DEPENDENCY_GRAPH.md in the workspace root with this exact table format:

| # | Function | File | Tier | Depends On | Status | Tested |
|---|----------|------|------|------------|--------|--------|

Rules for dependency analysis:
- Tier 0: Functions with no input dependencies (NewRequest, NewSchema)
- Tier 1: Functions that need RequestJSON from NewRequest, or SchemaJSON from NewSchema
- Tier 2: Functions that depend on BeginMessage (AppendTextBlock, AppendImageBlock, AppendDocumentBlock, EndMessage)
- Tier 3: Response parsers (GetResponseText, GetStopReason, etc.) — no code deps but logically follow builders
- Tier 4: Tool loop functions (AddAssistantRawResponse, AddToolResult) — depend on builders + parsers for meaningful tests
- Tier 5: CallClaudeAPI — HTTP action, integration tests need API key

Set Status=pending and Tested=no for all rows.
The "File" column must use the file mapping from ORCHESTRATOR.md.
Order rows by Tier, then alphabetically within each tier.

TASK 2 — SCAFFOLD
Create the .NET solution structure:

1. Create src/ClaudeAPIBuilder/ClaudeAPIBuilder.csproj targeting netstandard2.0 with Newtonsoft.Json NuGet reference
2. Create tests/ClaudeAPIBuilder.Tests/ClaudeAPIBuilder.Tests.csproj targeting net9.0 with these NuGet refs:
   - xunit
   - xunit.runner.visualstudio
   - Microsoft.NET.Test.Sdk
   - DotNetEnv
   - Xunit.SkippableFact
   - Project reference to src/ClaudeAPIBuilder
3. Create ClaudeAPIBuilder.sln at workspace root, add both projects
4. Create empty partial class files for each source file in the file mapping (just namespace + empty partial class)
5. Create empty test class files for each test file
6. Create tests/ClaudeAPIBuilder.Tests/Helpers/TestFixture.cs with:
   - Constructor calls DotNetEnv.Env.Load() (wrapped in try/catch for when .env doesn't exist)
   - Public property ApiKey => Environment.GetEnvironmentVariable("CLAUDE_API_KEY")
   - Public property HasApiKey => !string.IsNullOrEmpty(ApiKey)

TASK 3 — VERIFY BUILD
Run: dotnet build ClaudeAPIBuilder.sln
Fix any build errors.
Run: dotnet test ClaudeAPIBuilder.sln
Confirm 0 tests run (none written yet), no errors.

When done, report back:
- Confirm DEPENDENCY_GRAPH.md was created and how many functions are in it
- Confirm dotnet build succeeded
- Confirm dotnet test ran with no errors
- List any issues encountered
```

**After this subagent completes:** Verify `DEPENDENCY_GRAPH.md` exists and `dotnet build` succeeds. Then proceed to Phase 2.

---

### PHASE 2: Sequential Function Implementation

Launch `generalPurpose` subagents one at a time. Each subagent gets this prompt template (copy and adjust the context section based on progress):

```
You are implementing C# functions for the ClaudeAPIBuilder .NET project.

WORKSPACE: c:\Users\SohWenMing\workspace\claude_connection

SECURITY RULE: NEVER read the .env file. See .cursor/rules/env-security.mdc.

YOUR WORKFLOW — repeat for each function:

1. Read DEPENDENCY_GRAPH.md. Find the next row where Status=pending and all functions listed in "Depends On" have Status=done.
2. Read the function's specification in INTEGRATION_STUDIO_ACTIONS.md (search for the action by name — it has a detailed section with parameters, types, and purpose).
3. Read ARCHITECTURE.md section 5 for the C# implementation pattern (stateless JSON builder using Newtonsoft.Json.Linq).
4. Implement the function in the correct source file (see the "File" column in DEPENDENCY_GRAPH.md). The method goes on `public partial class ClaudeAPIBuilder` in namespace `ClaudeAPIBuilder`.
5. Write unit test(s) in the matching test file (e.g., RequestBuilder.cs → RequestBuilderTests.cs). Tests should:
   - Use [Fact] attribute with [Trait("Category", "Unit")]
   - Call the function and assert the JSON output is correct using Newtonsoft.Json to parse and inspect
   - For Tier 1+ functions, use earlier functions to create test input (e.g., call NewRequest first)
   - For response parsers (Tier 3), use hardcoded sample response JSON — see ARCHITECTURE.md section 8 for example response structures
   - NEVER make HTTP calls in unit tests
6. Run: dotnet test --filter "Category=Unit" from the workspace root
7. If tests fail, fix the implementation and re-run until they pass.
8. Update DEPENDENCY_GRAPH.md: set Status=done and Tested=yes for the completed function.
9. Go back to step 1 for the next function.

CONTEXT WINDOW MANAGEMENT:
After completing each function, assess your context usage. If you estimate you have used approximately 50% or more of your context window, STOP and report back with:
- Which functions you completed (list them)
- Which function is next in the dependency graph
- Any issues or notes for the next subagent
Do NOT try to squeeze in more functions — hand off cleanly.

IMPORTANT:
- Do NOT implement CallClaudeAPI (Tier 5). That is handled in Phase 3.
- Do NOT skip tests. Every function must have at least one passing test.
- Do NOT move to the next function until the current one passes all tests.
```

**Between subagents:** Read `DEPENDENCY_GRAPH.md` to check progress. If there are still `pending` functions (excluding CallClaudeAPI), launch the next subagent with the same prompt. Continue until all Tier 0–4 functions show Status=done.

---

### PHASE 3: Integration Tests

Once all Tier 0–4 functions are done, launch one `generalPurpose` subagent:

```
You are implementing the HTTP action and integration tests for ClaudeAPIBuilder.

WORKSPACE: c:\Users\SohWenMing\workspace\claude_connection

SECURITY RULE: NEVER read the .env file. See .cursor/rules/env-security.mdc.
The API key is loaded via DotNetEnv.Env.Load() + Environment.GetEnvironmentVariable("CLAUDE_API_KEY").
Tests MUST skip gracefully if the key is not set.

TASK 1 — Implement CallClaudeAPI

Read the specification in INTEGRATION_STUDIO_ACTIONS.md (Action 31) and the implementation pattern in ARCHITECTURE.md (section 5, the CallClaudeAPI example).

Implement in src/ClaudeAPIBuilder/HttpCaller.cs:
- Method: public void CallClaudeAPI(string requestJSON, string apiKey, string baseURL, out string responseJSON, out int statusCode, out string errorMessage)
- Uses HttpClient to POST to the baseURL
- Sets headers: Content-Type: application/json, x-api-key: {apiKey}, anthropic-version: 2023-06-01
- Returns response body, status code, and error message
- Wraps in try/catch, returns exception message on failure

TASK 2 — Write integration tests

Create tests/ClaudeAPIBuilder.Tests/IntegrationTests.cs with:
- Use IClassFixture<TestFixture> to get the fixture with DotNetEnv loaded
- All tests use [SkippableFact] and [Trait("Category", "Integration")]
- Each test starts with: Skip.If(!_fixture.HasApiKey, "CLAUDE_API_KEY not set in .env");

Tests to write:
1. SimpleChat — NewRequest → SetSystemPrompt → AddUserMessage → CallClaudeAPI → GetResponseText. Assert non-empty response text and StatusCode 200.
2. MultiTurn — Build a 3-message conversation, assert Claude responds coherently.
3. ToolUseLoop — Register a tool (e.g., get_weather), send a message that triggers it, verify HasToolUse=true, extract tool call with GetToolCall, add tool result with AddToolResult, send again, verify final text response.
4. ThinkingMode — EnableThinking with 2048 budget, send a reasoning question, verify GetThinkingText returns non-empty.
5. ErrorHandling — Send request with empty API key, verify StatusCode != 200 and ErrorMessage is populated.

Use model "claude-sonnet-4-20250514" and max_tokens 1024 for all tests to minimize cost.

TASK 3 — Run all tests

Run: dotnet test ClaudeAPIBuilder.sln
Verify all unit tests still pass and integration tests pass (or skip if no key).
Update DEPENDENCY_GRAPH.md: set CallClaudeAPI Status=done, Tested=yes.

When done, report:
- All test results (pass/fail/skip counts)
- Any issues encountered
- Confirm DEPENDENCY_GRAPH.md shows all 33 functions as done
```

---

### PHASE 4: Documentation

Launch one `generalPurpose` subagent:

```
You are writing documentation for the ClaudeAPIBuilder project.

WORKSPACE: c:\Users\SohWenMing\workspace\claude_connection

Read these files for context:
- ARCHITECTURE.md (current architecture doc)
- INTEGRATION_STUDIO_ACTIONS.md (current action definitions)
- DEPENDENCY_GRAPH.md (verify all functions are done)
- ORCHESTRATOR.md (file mapping and conventions)

Produce THREE deliverables:

DELIVERABLE 1 — NEW FILE: docs/usage-guide.md

A user guide for OutSystems developers who ONLY understand low-code. They cannot read C#. They work in Service Studio. Write as if explaining to someone who has never seen code.

Structure:
1. "What This Library Does" — plain language, no jargon
2. "Setting Up" — how to add the extension dependency in Service Studio, how to set the API key in Service Center (Site Property)
3. "Quick Start: Simple Chat" — step-by-step how to drag Claude_SimpleChat onto a Server Action flow, wire inputs, use the output. Include the exact parameter names and what to put in each one.
4. "Having a Conversation" — how to use Claude_ChatWithHistory with a list of messages
5. "Using Extended Thinking" — how to use Claude_ChatWithThinking
6. "Advanced: Building Custom Requests" — how to use the builder pattern (Claude_NewRequest, Claude_SetSystem, Claude_AddUserMessage, etc.) for cases SimpleChat doesn't cover
7. "Advanced: Tool Use" — step-by-step flow for the agentic tool loop, including how to define a tool, handle tool calls in a loop, and return results
8. "Advanced: Images and Documents" — how to send images and PDFs
9. "Troubleshooting" — common errors (401 = bad API key, 400 = bad request, timeout, etc.)
10. "Reference: All Available Actions" — simple table with action name, what it does, and when to use it. No C# signatures.

Tone: friendly, patient, assumes reader is smart but unfamiliar with APIs and code. Use analogies where helpful. Use OutSystems terminology (Server Action, Structure, Site Property, Service Center, etc.).

DELIVERABLE 2 — UPDATE: ARCHITECTURE.md

Update these sections:
- Section 9 ("Development Workflow"): Replace the IS GUI workflow with the .NET assembly import workflow. Remove all references to "Edit Source Code" generating stubs, Mss/ss prefixes, and manually defining actions in IS.
- File organization: Update to reflect the actual solution structure (src/ClaudeAPIBuilder/, tests/ClaudeAPIBuilder.Tests/, etc.)
- Add a new section 9.x: "Running Tests" explaining dotnet test commands
- Keep all other sections (1-8, 10-11) unchanged — they are still accurate

DELIVERABLE 3 — UPDATE: INTEGRATION_STUDIO_ACTIONS.md

- Naming Conventions section: Add a note that when importing from .NET assembly, you write clean method names. IS adds its own internal prefixes.
- "Generated C# signature" in each action section: Update to show clean signatures without Mss/ss prefixes
- "Integration Studio Setup Checklist": Rewrite Step 3 from "Define All 33 Actions" to "Import from .NET Assembly" — describe pointing IS at the compiled DLL, selecting methods, and IS auto-creating actions
- Keep all parameter tables unchanged — they are still the IS GUI names

When done, report what you created/updated and any issues.
```

---

## Orchestrator Checklist

Use this to track your progress across phases:

- [ ] **Phase 1**: Read DEPENDENCY_GRAPH.md — confirm all 33 functions listed, `dotnet build` succeeds
- [ ] **Phase 2**: Read DEPENDENCY_GRAPH.md — confirm all Tier 0–4 functions show Status=done, Tested=yes
- [ ] **Phase 3**: Read DEPENDENCY_GRAPH.md — confirm CallClaudeAPI shows Status=done. Run `dotnet test` to verify all pass.
- [ ] **Phase 4**: Confirm `docs/usage-guide.md` exists. Confirm ARCHITECTURE.md and INTEGRATION_STUDIO_ACTIONS.md were updated.
- [ ] **Done**: All 33 functions implemented and tested. DLL ready at `src/ClaudeAPIBuilder/bin/Debug/netstandard2.0/ClaudeAPIBuilder.dll`. Docs complete.

## Between Subagents

After each subagent completes:

1. Read `DEPENDENCY_GRAPH.md` to check progress
2. If the subagent reported errors, investigate before launching the next one
3. Optionally run `dotnet test --filter "Category=Unit"` to sanity-check
4. Launch the next subagent per the phase sequence above

## Recovering from Failures

If a subagent fails or produces broken code:

1. Read the failing test output
2. Read the source file with the broken function
3. Launch a new subagent with a prompt that includes the error details and asks it to fix the specific function before continuing
