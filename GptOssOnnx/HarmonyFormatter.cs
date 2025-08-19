using System.Text;

namespace GptOssOnnx;

/// <summary>
/// Harmony Response Format Helper for GPT-OSS Models
/// Based on OpenAI's Harmony format specification
/// </summary>
public static class HarmonyFormatter
{
    /// <summary>
    /// Formats a simple user message in Harmony format
    /// </summary>
    public static string FormatUserMessage(string content)
    {
        return $"<|start|>user<|message|>{content}<|end|>";
    }
    
    /// <summary>
    /// Formats an assistant message in Harmony format
    /// </summary>
    public static string FormatAssistantMessage(string content, string channel = "final")
    {
        return $"<|start|>assistant<|channel|>{channel}<|message|>{content}<|end|>";
    }
    
    /// <summary>
    /// Formats a system message in Harmony format
    /// </summary>
    public static string FormatSystemMessage(string content)
    {
        return $"<|start|>system<|message|>{content}<|end|>";
    }
    
    /// <summary>
    /// Formats a developer message in Harmony format
    /// </summary>
    public static string FormatDeveloperMessage(string content)
    {
        return $"<|start|>developer<|message|>{content}<|end|>";
    }
    
    /// <summary>
    /// Formats a conversation with multiple messages in Harmony format
    /// </summary>
    public static string FormatConversation(List<HarmonyMessage> messages, bool addGenerationPrompt = true)
    {
        var builder = new StringBuilder();
        
        foreach (var message in messages)
        {
            switch (message.Role.ToLower())
            {
                case "user":
                    builder.AppendLine(FormatUserMessage(message.Content));
                    break;
                case "assistant":
                    builder.AppendLine(FormatAssistantMessage(message.Content, message.Channel ?? "final"));
                    break;
                case "system":
                    builder.AppendLine(FormatSystemMessage(message.Content));
                    break;
                case "developer":
                    builder.AppendLine(FormatDeveloperMessage(message.Content));
                    break;
            }
        }
        
        // Add generation prompt if requested
        if (addGenerationPrompt)
        {
            builder.AppendLine("<|start|>assistant");
        }
        
        return builder.ToString().TrimEnd();
    }
    
    /// <summary>
    /// Formats a tool call in Harmony format
    /// </summary>
    public static string FormatToolCall(string toolName, string arguments, string contentType = "json")
    {
        return $"<|start|>assistant to=functions.{toolName}<|channel|>commentary {contentType}<|message|>{arguments}<|call|>";
    }
    
    /// <summary>
    /// Formats a tool response in Harmony format
    /// </summary>
    public static string FormatToolResponse(string toolName, string content)
    {
        return $"<|start|>functions.{toolName} to=assistant<|channel|>commentary<|message|>{content}<|end|>";
    }
    
    /// <summary>
    /// Formats a chain-of-thought reasoning message
    /// </summary>
    public static string FormatReasoningMessage(string content)
    {
        return $"<|start|>assistant<|channel|>analysis<|message|>{content}<|end|>";
    }
    
    /// <summary>
    /// Formats a final response message
    /// </summary>
    public static string FormatFinalMessage(string content)
    {
        return $"<|start|>assistant<|channel|>final<|message|>{content}<|return|>";
    }
    
    /// <summary>
    /// Creates a simple conversation prompt
    /// </summary>
    public static string CreateSimplePrompt(string userMessage, string? systemMessage = null)
    {
        var messages = new List<HarmonyMessage>();
        
        if (!string.IsNullOrEmpty(systemMessage))
        {
            messages.Add(new HarmonyMessage { Role = "system", Content = systemMessage });
        }
        
        messages.Add(new HarmonyMessage { Role = "user", Content = userMessage });
        
        return FormatConversation(messages);
    }
    
    /// <summary>
    /// Extracts the generated text from a Harmony format response
    /// </summary>
    public static string ExtractGeneratedText(string harmonyResponse)
    {
        // Look for the final message content
        var finalPattern = "<|channel|>final<|message|>";
        var startIndex = harmonyResponse.IndexOf(finalPattern);
        
        if (startIndex >= 0)
        {
            startIndex += finalPattern.Length;
            var endIndex = harmonyResponse.IndexOf("<|return|>", startIndex);
            
            if (endIndex >= 0)
            {
                return harmonyResponse.Substring(startIndex, endIndex - startIndex).Trim();
            }
        }
        
        // Fallback: look for any message content
        var messagePattern = "<|message|>";
        startIndex = harmonyResponse.LastIndexOf(messagePattern);
        
        if (startIndex >= 0)
        {
            startIndex += messagePattern.Length;
            var endIndex = harmonyResponse.IndexOf("<|end|>", startIndex);
            
            if (endIndex >= 0)
            {
                return harmonyResponse.Substring(startIndex, endIndex - startIndex).Trim();
            }
        }
        
        return harmonyResponse.Trim();
    }
    
    /// <summary>
    /// Checks if a response contains the end of generation marker
    /// </summary>
    public static bool IsGenerationComplete(string response)
    {
        return response.Contains("<|return|>");
    }
}

/// <summary>
/// Represents a message in Harmony format
/// </summary>
public class HarmonyMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Channel { get; set; }
    public string? Thinking { get; set; }
    public List<HarmonyToolCall>? ToolCalls { get; set; }
}

/// <summary>
/// Represents a tool call in Harmony format
/// </summary>
public class HarmonyToolCall
{
    public string Name { get; set; } = string.Empty;
    public string Arguments { get; set; } = string.Empty;
    public string ContentType { get; set; } = "json";
} 