# Summarizer.Api - Getting Started

This project is a .NET 10 Minimal API that uses Microsoft Semantic Kernel and Ollama to provide AI-powered summarization with built-in MLOps observability.

## 📋 Prerequisites

1.  **.NET 10 SDK**: Ensure you have the latest .NET SDK installed.
2.  **Ollama**: Install [Ollama](https://ollama.com/) and ensure the service is running.
3.  **Model**: Pull the default model used by the API:
    ```bash
    ollama pull llama3.2
    ```

## 🚀 Running the Service

1.  **Restore and Build**:
    ```bash
    dotnet build
    ```

2.  **Run the Application**:
    ```bash
    dotnet run
    ```
    The API will be available at `http://localhost:5124` (as defined in `Properties/launchSettings.json`).

## 🧪 Validation & Testing

### 1. Web UI (Manual Testing)
Navigate to `http://localhost:5124` in your browser.
- Click **"Mock Data"** to populate the text area.
- Click **"Summarize"** to see real-time streaming AI results.

### 2. Testing via CLI (cURL)
You can test the streaming endpoint directly:
```bash
curl -X POST http://localhost:5124/api/summarize-stream \
     -H "Content-Type: application/json" \
     -d '{"content":"The project is progressing well. We have implemented MLOps tracking and real-time streaming.", "source": 3}'
```

### 3. Validating MLOps Metrics
To verify that model latency and metadata are being tracked correctly:
```bash
curl http://localhost:5124/api/mlops/metrics
```
*Note: You must perform at least one summarization before metrics will appear.*

### 4. Database Verification
To inspect the stored history and metadata directly:
```bash
sqlite3 memory.db "SELECT ModelName, LatencyMs, Summary FROM NotificationHistory ORDER BY Timestamp DESC LIMIT 1;"
```

## 🛠️ Project Structure
- **Program.cs**: API routes and MLOps instrumentation.
- **Services/**: Logic for AI (Semantic Kernel) and Database (SQLite).
- **Models/**: Data contracts and MLOps metadata definitions.
- **GEMINI.md**: Detailed project instructions and architectural notes.
