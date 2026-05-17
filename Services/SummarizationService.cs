using Microsoft.SemanticKernel;
using Summarizer.Api.Models;
using System.Text;

namespace Summarizer.Api.Services;

public class SummarizationService(Kernel kernel)
{
    public async IAsyncEnumerable<string> SummarizeStreamingAsync(string content, NotificationSource source)
    {
        string channelContext = source switch
        {
            NotificationSource.Sms => "SMS Digest Assistant. Focus on senders and key messages.",
            NotificationSource.Email => "Email Inbox Manager. Focus on senders, subjects, and urgent requests.",
            NotificationSource.InApp => "System Security Monitor. Focus on critical alerts and system paths.",
            _ => "Chat Thread Historian. Focus on participants and the core topics discussed."
        };

        var prompt = $"""
            ### ROLE
            {channelContext}

            ### TASK
            Provide a STRICT, CONCISE summary of the text provided in the "CONTENT" section below.

            ### CONSTRAINTS
            1. ONLY summarize the information present in the <CONTENT> tags.
            2. DO NOT include any information, names, or tasks that are NOT in the <CONTENT>.
            3. DO NOT use any previous knowledge or context.
            4. If the <CONTENT> provided lacks extractable information, state "No valid content to summarize."
            5. Output must be a bulleted list.
            6. DO NOT echo or repeat the provided input content.

            <CONTENT>
            {content}
            </CONTENT>

            ### REQUIRED OUTPUT FORMAT
            URGENCY: [Low/Medium/High]
            SUMMARY:
            - [Key point 1]
            - [Key point 2]
            - [Key point 3]
            """;

        var streamingResult = kernel.InvokePromptStreamingAsync(prompt);
        
        await foreach (var chunk in streamingResult)
        {
            yield return chunk.ToString() ?? "";
        }
    }
}
