# Summarizer.Api - Project Instructions

This project is a .NET 10.0 Minimal API that provides AI-powered summarization for various notification sources (SMS, Email, In-App, Chat). It leverages Microsoft Semantic Kernel with Ollama for AI processing and SQLite for persistent storage.

## Architecture & Tech Stack

- **Framework:** .NET 10.0 (Minimal APIs)
- **AI Orchestration:** Microsoft Semantic Kernel
- **AI Model:** Ollama (default: `llama3.2`)
- **Database:** SQLite (`memory.db`)
- **Data Mocking:** Bogus (English locale)
- **Performance:** Response streaming implemented for real-time AI feedback.
- **Accuracy:** History injection (RAG) is currently disabled to ensure strict grounding and prevent hallucinations.
- **MLOps:** Model Observability implemented (tracking Latency, Model Metadata, and Prompt Versions).

## Coding Standards & Conventions

- **Language Version:** C# 13
- **Coding Style:** Modular architecture with separation of concerns.
- **Dependency Injection:** Services registered in `Program.cs`.
- **Async/Await:** All I/O and AI operations are asynchronous.
- **Streaming:** Use `IAsyncEnumerable` and `Results.Stream` for AI responses.

## Key Files

- `Program.cs`: Application entry point, API route definitions, and MLOps instrumentation.
- `Models/NotificationModels.cs`: Core data structures, including MLOps metadata fields.
- `Services/DatabaseService.cs`: SQLite data access and performance metrics retrieval.
- `Services/SummarizationService.cs`: Semantic Kernel logic and strict grounding prompt.
- `Services/DataGenerator.cs`: Enhanced mock data generation (English).
- `memory.db`: SQLite database file.

## Future Improvements

- Add UI visualization for MLOps metrics.
- Re-introduce RAG/History with better formatting and filtering.
- Implement structured logging.
- Add unit and integration tests.
