# Semantic Kernel Prompt Patterns

## Summarization Pattern
```text
{{$systemInstructions}}

PAST CONTEXT:
{{$historicalContext}}

CONTENT TO PROCESS:
{{$input}}

Return format:
URGENCY: [Low/Medium/High]
SUMMARY: [Text]
```

## Prompt Best Practices
1. **Delimiters:** Use clear delimiters like `---` or block labels (e.g., `CONTENT:`) to separate instructions from data.
2. **Few-Shot Examples:** Provide 1-2 examples of desired output for complex tasks.
3. **Negative Constraints:** Clearly state what the AI should NOT do (e.g., "Do not include introductory text").
