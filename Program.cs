using Microsoft.SemanticKernel;
using Summarizer.Api.Models;
using Summarizer.Api.Services;
using System.Text;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SETUP ---
const string ModelId = "llama3.2";
var ollamaUri = new Uri("http://localhost:11434");

builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton(sp => 
{
    var kBuilder = Kernel.CreateBuilder();
    kBuilder.AddOllamaChatCompletion(ModelId, ollamaUri);
    return kBuilder.Build();
});
builder.Services.AddScoped<SummarizationService>();

var app = builder.Build();

// --- 2. API ENDPOINTS ---

// MLOps Metrics Endpoint
app.MapGet("/api/mlops/metrics", async (DatabaseService db) => 
{
    var metrics = await db.GetMetricsAsync();
    return Results.Ok(metrics);
});

// Channel-Specific Data Generation
app.MapGet("/api/generate-test-data", (NotificationSource source) => 
{
    var content = DataGenerator.Generate(source);
    return Results.Ok(new { thread = content });
});

// Streaming Channel-Aware Summarizer
app.MapPost("/api/summarize-stream", async (SummaryRequest request, SummarizationService summarizer, DatabaseService db) =>
{
    if (string.IsNullOrWhiteSpace(request.Content))
        return Results.BadRequest("No content provided.");

    return Results.Stream(async (stream) => 
    {
        var sw = Stopwatch.StartNew();
        var fullSummary = new StringBuilder();
        await foreach (var chunk in summarizer.SummarizeStreamingAsync(request.Content, request.Source))
        {
            fullSummary.Append(chunk);
            var buffer = Encoding.UTF8.GetBytes(chunk);
            await stream.WriteAsync(buffer);
            await stream.FlushAsync();
        }
        sw.Stop();

        // SAVE TO SQLITE AFTER STREAMING COMPLETES WITH MLOPS METADATA
        await db.SaveNotificationAsync(new NotificationHistory
        {
            Source = request.Source,
            Content = request.Content,
            Summary = fullSummary.ToString(),
            ModelName = ModelId,
            LatencyMs = sw.ElapsedMilliseconds,
            PromptVersion = "v1.0-grounded"
        });
    }, "text/plain");
});

// UI Landing Page
app.MapGet("/", () => Results.Content($$"""
    <html>
        <body style="font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; padding: 40px; line-height: 1.6; max-width: 900px; margin: auto; background: #f0f2f5;">
            <div style="background: white; padding: 30px; border-radius: 12px; box-shadow: 0 8px 16px rgba(0,0,0,0.08);">
                <h1 style="color:#1a73e8; margin-top: 0;">Fast AI Summarizer</h1>
                <p style="color: #5f6368;">Summaries are stored in <code>memory.db</code> and streamed in real-time.</p>
                
                <div style="display: flex; gap: 20px; margin-bottom: 20px;">
                    <div style="flex: 1;">
                        <label><b>Select Channel:</b></label><br>
                        <select id="sourceType" style="padding: 10px; width: 100%; border-radius: 8px; border: 1px solid #dadce0; margin-top: 5px;">
                            <option value="3">Chat Thread</option>
                            <option value="0">SMS Channel</option>
                            <option value="1">Email Inbox</option>
                            <option value="2">In-App Notifications</option>
                        </select>
                    </div>
                </div>

                <label><b>Raw Content:</b></label><br>
                <textarea id="content" rows="8" style="width: 100%; padding: 15px; border: 1px solid #dadce0; border-radius: 8px; margin-top: 5px; resize: vertical;"></textarea><br><br>
                
                <div style="display: flex; gap: 10px;">
                    <button onclick="generateData()" style="padding: 12px 20px; background: #ea4335; color: white; border: none; border-radius: 8px; cursor: pointer; transition: background 0.2s;"> Mock Data</button>
                    <button id="summarizeBtn" onclick="summarize()" style="padding: 12px 25px; background: #1a73e8; color: white; border: none; border-radius: 8px; cursor: pointer; font-weight: bold; flex: 1; transition: background 0.2s;">Summarize</button>
                </div>
                
                <hr style="margin: 30px 0; border: 0; border-top: 1px solid #eee;">
                <h3>AI Response:</h3>
                <div id="result" style="background: #f8f9fa; padding: 20px; border-radius: 8px; border-left: 6px solid #1a73e8; white-space: pre-wrap; color: #3c4043; min-height: 100px; font-size: 1.1em;">Ready...</div>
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
                    const btn = document.getElementById('summarizeBtn');
                    
                    if (!content) return alert("Please provide content.");

                    resultDiv.innerText = "";
                    btn.disabled = true;
                    btn.innerText = "Processing...";
                    
                    try {
                        const response = await fetch('/api/summarize-stream', {
                            method: 'POST',
                            headers: { 'Content-Type': 'application/json' },
                            body: JSON.stringify({ content: content, source: source })
                        });

                        const reader = response.body.getReader();
                        const decoder = new TextDecoder();
                        
                        while (true) {
                            const { done, value } = await reader.read();
                            if (done) break;
                            
                            const chunk = decoder.decode(value, { stream: true });
                            resultDiv.innerText += chunk;
                        }
                    } catch (err) {
                        resultDiv.innerText = "Error: " + err.message;
                    } finally {
                        btn.disabled = false;
                        btn.innerText = "Summarize";
                    }
                }
            </script>
        </body>
    </html>
    """, "text/html"));

app.Run();
