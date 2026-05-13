using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Ollama;
using Microsoft.Data.Sqlite;
using Bogus;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SETUP ---
var ollamaUri = new Uri("http://localhost:11434");
const string dbPath = "Data Source=memory.db";

// Ensure the table exists on startup
using (var connection = new SqliteConnection(dbPath))
{
    connection.Open();
    var tableCmd = connection.CreateCommand();
    tableCmd.CommandText = """
        CREATE TABLE IF NOT EXISTS NotificationHistory (
            Id TEXT PRIMARY KEY, 
            Source TEXT, 
            Content TEXT, 
            Summary TEXT, 
            Timestamp DATETIME
        )
    """;
    tableCmd.ExecuteNonQuery();
}

builder.Services.AddSingleton(sp => 
{
    var kBuilder = Kernel.CreateBuilder();
    kBuilder.AddOllamaChatCompletion("llama3.2", ollamaUri);
    return kBuilder.Build();
});

var app = builder.Build();

// --- 2. API ENDPOINTS ---

// Channel-Specific Data Generation
app.MapGet("/api/generate-test-data", (NotificationSource source) => 
{
    var content = DataGenerator.Generate(source);
    return Results.Ok(new { thread = content });
});

// Channel-Aware Summarizer with Manual SQLite RAG
app.MapPost("/api/summarize", async (SummaryRequest request, Kernel kernel) =>
{
    if (string.IsNullOrWhiteSpace(request.Content))
        return Results.BadRequest("No content provided.");

    // RAG: Manually pull the last 2 relevant summaries from SQLite for context
    string historicalContext = "";
    using (var connection = new SqliteConnection(dbPath))
    {
        await connection.OpenAsync();
        var selectCmd = connection.CreateCommand();
        selectCmd.CommandText = "SELECT Summary FROM NotificationHistory ORDER BY Timestamp DESC LIMIT 2";
        using var reader = await selectCmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            historicalContext += $"- Past Knowledge: {reader.GetString(0)}\n";
        }
    }

    // Select the prompt personality based on the source channel
    string systemInstructions = request.Source switch
    {
        NotificationSource.Sms => "You are an SMS Digest assistant. Group by sender and summarize.",
        NotificationSource.Email => "You are an Email Inbox Manager. Highlight urgent items.",
        NotificationSource.InApp => "You are a System Monitor. Detect common error themes.",
        _ => "You are a Chat Historian. Focus on decisions and action items."
    };

    var prompt = $"""
        {systemInstructions}
        
        {(string.IsNullOrEmpty(historicalContext) ? "" : "PAST CONTEXT:\n" + historicalContext)}

        CONTENT TO PROCESS:
        {request.Content}

        Return format:
        URGENCY: [Low/Medium/High]
        SUMMARY: [Text]
        """;

    try 
    {
        var result = await kernel.InvokePromptAsync(prompt);
        var summary = result.ToString();

        // SAVE TO SQLITE
        using (var connection = new SqliteConnection(dbPath))
        {
            await connection.OpenAsync();
            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = "INSERT INTO NotificationHistory (Id, Source, Content, Summary, Timestamp) VALUES ($id, $source, $content, $summary, $time)";
            insertCmd.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
            insertCmd.Parameters.AddWithValue("$source", request.Source.ToString());
            insertCmd.Parameters.AddWithValue("$content", request.Content);
            insertCmd.Parameters.AddWithValue("$summary", summary);
            insertCmd.Parameters.AddWithValue("$time", DateTime.Now);
            await insertCmd.ExecuteNonQueryAsync();
        }

        return Results.Ok(new { 
            summary = summary, 
            contextUsed = !string.IsNullOrEmpty(historicalContext) 
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"AI Error: {ex.Message}");
    }
});

// UI Landing Page
app.MapGet("/", () => Results.Content($$"""
    <html>
        <body style="font-family: sans-serif; padding: 40px; line-height: 1.6; max-width: 900px; margin: auto; background: #f4f4f9;">
            <div style="background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1);">
                <h1 style="color:#333;">Persisted AI Summarizer</h1>
                <p>Data is currently being saved to <code>memory.db</code> via SQLite.</p>
                
                <label><b>Select Channel:</b></label><br>
                <select id="sourceType" style="padding: 10px; width: 250px; margin-bottom: 20px; border-radius: 5px;">
                    <option value="3">Chat Thread</option>
                    <option value="0">SMS Channel</option>
                    <option value="1">Email Inbox</option>
                    <option value="2">In-App Notifications</option>
                </select><br>

                <label><b>Raw Content:</b></label><br>
                <textarea id="content" rows="10" style="width: 100%; padding: 15px; border: 1px solid #ddd; border-radius: 5px;"></textarea><br><br>
                
                <button onclick="generateData()" style="padding: 12px 20px; background: #6c757d; color: white; border: none; border-radius: 5px; cursor: pointer;"> Mock Data</button>
                <button onclick="summarize()" style="padding: 12px 25px; background: #007bff; color: white; border: none; border-radius: 5px; cursor: pointer; font-weight: bold;">✨ Summarize</button>
                
                <hr style="margin: 30px 0; border: 0; border-top: 1px solid #eee;">
                <h3>AI Response:</h3>
                <div id="result" style="background: #fdfdfe; padding: 20px; border-radius: 8px; border-left: 5px solid #007bff; white-space: pre-wrap; color: #444;">Ready...</div>
            </div>

            <script>
                async function generateData() {
                    const source = document.getElementById('sourceType').value;
                    const response = await fetch(`/api/generate-test-data?source=${source}`);
                    const data = await response.json();
                    document.getElementById('content').value = data.thread;
                }

                async function summarize() {
                    const content = document.getElementById('content').value;
                    const source = parseInt(document.getElementById('sourceType').value);
                    const resultDiv = document.getElementById('result');
                    resultDiv.innerText = "Processing...";
                    
                    const response = await fetch('/api/summarize', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify({ content: content, source: source })
                    });
                    
                    const data = await response.json();
                    resultDiv.innerText = (data.contextUsed ? "SQLite History Loaded\n\n" : "") + data.summary;
                }
            </script>
        </body>
    </html>
    """, "text/html"));

app.Run();

// --- 3. MODELS & HELPERS ---

public enum NotificationSource { Sms = 0, Email = 1, InApp = 2, ChatThread = 3 }
public record SummaryRequest(string Content, NotificationSource Source);

public static class DataGenerator
{
    private static readonly Faker _faker = new();
    public static string Generate(NotificationSource source) => source switch
    {
        NotificationSource.Sms => string.Join("\n", Enumerable.Range(1, 3).Select(_ => $"From: {_faker.Phone.PhoneNumber()} | {_faker.Hacker.Phrase()}")),
        NotificationSource.Email => $"Subject: {_faker.Company.CatchPhrase()}\nFrom: {_faker.Internet.Email()}\nBody: {_faker.Lorem.Paragraph()}",
        NotificationSource.InApp => $"[Alert] {_faker.System.FileName()} update: {_faker.System.Exception().Message}",
        _ => string.Join("\n", Enumerable.Range(1, 5).Select(_ => $"{_faker.Name.FirstName()}: {_faker.Hacker.Phrase()}"))
    };
}