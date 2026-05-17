# Summarizer.Api - Project Instructions

This project is a .NET 10.0 Minimal API that provides AI-powered summarization for various notification sources (SMS, Email, In-App, Chat). It leverages Microsoft Semantic Kernel with Ollama for AI processing and SQLite for persistent storage of summaries and historical context (RAG).

## Architecture & Tech Stack

- **Framework:** .NET 10.0 (Minimal APIs)
- **AI Orchestration:** Microsoft Semantic Kernel
- **AI Model:** Ollama (default: `llama3.2`)
- **Database:** SQLite (`memory.db`)
- **Data Mocking:** Bogus

## Coding Standards & Conventions

- **Language Version:** C# 13
- **Coding Style:** Follow standard .NET Minimal API patterns. Keep logic concise.
- **Dependency Injection:** Use Singleton/Scoped services via `builder.Services` as appropriate.
- **Error Handling:** Use `Results.Problem` or `Results.BadRequest` for API responses.
- **Async/Await:** Use asynchronous methods for I/O operations (database, AI calls).
- **Naming:** Follow standard PascalCase for classes/methods and camelCase for local variables.

## Workflow

1.  **AI Prompts:** When modifying prompts, ensure they are clearly delimited and use historical context when available.
2.  **Database:** Schema changes should be handled in `Program.cs` for now (startup check).
3.  **Testing:** As the project grows, introduce XUnit or NUnit tests for the core logic.

## Key Files

- `Program.cs`: Contains all API endpoints, AI logic, and database initialization.
- `Summarizer.Api.csproj`: Project configuration and package references.
- `memory.db`: SQLite database file (ignored by git).

## Future Improvements

- Refactor `Program.cs` into separate Services and Models as complexity increases.
- Implement structured logging.
- Add unit and integration tests.
- Enhance RAG implementation with vector search (if needed).
