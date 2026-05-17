# Semantic Kernel Configuration

## Ollama Setup
In .NET Minimal APIs:

```csharp
builder.Services.AddSingleton(sp => 
{
    var kBuilder = Kernel.CreateBuilder();
    kBuilder.AddOllamaChatCompletion("model-name", new Uri("http://localhost:11434"));
    return kBuilder.Build();
});
```

## Adding Plugins
```csharp
kernel.ImportPluginFromType<MyPlugin>();
```

## Invoking Prompts
```csharp
var result = await kernel.InvokePromptAsync(prompt, new KernelArguments { ["input"] = "text" });
```
