---
name: semantic-kernel-assistant
description: Expertise in Microsoft Semantic Kernel (SK). Use for configuring kernels, writing semantic functions/prompts, managing plugins, and integrating with connectors like Ollama.
---

# Semantic Kernel Assistant

This skill provides specialized knowledge for building applications with Microsoft Semantic Kernel in .NET.

## Core Workflows

### 1. Kernel Configuration
When setting up or modifying the `Kernel`, ensure that connectors are properly configured and dependencies are registered in the DI container.

- **Ollama:** Ensure the correct model name and URI are used.
- **DI:** Register the `Kernel` as a Singleton or Scoped service depending on the application needs.

### 2. Prompt Engineering
Use structured prompts for better reliability. 
- See [references/prompts.md](references/prompts.md) for detailed prompt patterns.
- Always include explicit instructions, context markers (e.g., `PAST CONTEXT:`), and output format requirements.

### 3. Plugin Management
Organize custom logic into Semantic Kernel Plugins.
- Prefer `KernelFunction` attributes for automatic discovery.
- Use `Description` attributes to help the AI understand function purpose.

## Best Practices
- **Asynchrony:** Always use `async/await` for kernel invocations.
- **Error Handling:** Wrap kernel calls in try-catch blocks to handle potential AI service failures.
- **Telemetry:** Use Semantic Kernel's built-in logging and telemetry features for debugging.

## References
- [Configuration Guide](references/configuration.md)
- [Prompt Patterns](references/prompts.md)
