using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Ollama;
using Bogus;


#pragma warning disable SKEXP0070

var builder = WebApplication.CreateBuilder(args);

// 1. REGISTER THE AI KERNEL
// This makes the AI "Brain" available to any part of your app
builder.Services.AddSingleton(sp => 
{
    var kBuilder = Kernel.CreateBuilder();
    kBuilder.AddOllamaChatCompletion("llama3.2", new Uri("http://localhost:11434"));
    return kBuilder.Build();
});

var app = builder.Build();

app.MapGet("/api/generate-test-data", () => 
{
    var randomThread = DataGenerator.GenerateConversation(8);
    return Results.Ok(new { thread = randomThread });
});

app.MapGet("/", () => Results.Content("""
    <html>
        <body style="font-family: sans-serif; padding: 40px; line-height: 1.6;">
            <h1>AI Summarizer</h1>
            <p>Enter a chat thread below to test the local Llama 3 model:</p>
            <textarea id="thread" rows="10" style="width: 100%; padding: 10px;"></textarea><br><br>
            <button onclick="summarize()" style="padding: 10px 20px; cursor: pointer;">Summarize</button>
            <h3>Result:</h3>
            <div id="result" style="background: #f4f4f4; padding: 20px; border-radius: 8px; white-space: pre-wrap;"></div>
            <button onclick="generateData()" style="padding: 10px; background: #ddd; border: none; margin-right: 10px;">Generate Mock Data</button>
            <script>
                async function generateData() {
                    const response = await fetch('/api/generate-test-data');
                    const data = await response.json();
                    document.getElementById('thread').value = data.thread;
                }
                async function summarize() {
                    const content = document.getElementById('thread').value;
                    const resultDiv = document.getElementById('result');
                    resultDiv.innerText = "Processing with local AI...";
                    
                    const response = await fetch('/api/summarize', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify({ threadContent: content })
                    });
                    
                    const data = await response.json();
                    resultDiv.innerText = data.summary;
                }
            </script>
        </body>
    </html>
    """, "text/html"));

// 2. THE API ENDPOINT
app.MapPost("/api/summarize", async (SummaryRequest request, Kernel kernel) =>
{
    if (string.IsNullOrWhiteSpace(request.ThreadContent))
        return Results.BadRequest("No content provided to summarize.");

    // The AI Prompt logic
    var prompt = """
        Summarize the following chat thread. 
        Focus on:
        - Decisions made
        - Action items
        
        THREAD:
        {{$input}}
        """;

    try 
    {
        var result = await kernel.InvokePromptAsync(prompt, new() { ["input"] = request.ThreadContent });
        return Results.Ok(new { summary = result.ToString() });
    }
    catch (Exception ex)
    {
        return Results.Problem($"AI Error: {ex.Message}");
    }
});

app.Run();

// 3. THE DATA MODEL
public record SummaryRequest(string ThreadContent);


public static class DataGenerator
{
    public static string GenerateConversation(int messageCount = 5)
    {
        var faker = new Faker();
        var messages = new List<string>();

        for (int i = 0; i < messageCount; i++)
        {
            var user = faker.Name.FirstName();
            var text = faker.Hacker.Phrase(); // Generates "tech-speak"
            messages.Add($"{user}: {text}");
        }

        return string.Join("\n", messages);
    }
}