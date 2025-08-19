using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Text.Json;

namespace GptOssOnnx;

/// <summary>
/// Main program class for running GPT-OSS-20B model using ONNX Runtime
/// </summary>
class Program
{
    private static GptOssModel? _model;
    private static readonly string ModelPath = "gpt-oss-20b-onnx";
    private static readonly string ConfigPath = "appsettings.json";
    
    static async Task Main(string[] args)
    {
        Console.WriteLine("GPT-OSS-20B ONNX Runtime Inference Engine");
        Console.WriteLine("=========================================");
        Console.WriteLine("Using GPT-OSS BPE Tokenizer with Harmony Format Support");
        Console.WriteLine("Based on research from HuggingFace and OpenAI documentation");
        
        try
        {
            // Load configuration
            var config = LoadConfiguration();
            
            // Initialize ONNX Runtime session and model
            await InitializeModel(config);
            
            // Main inference loop
            await RunInferenceLoop();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        finally
        {
            // Cleanup
            _model?.Dispose();
        }
    }
    
    /// <summary>
    /// Loads application configuration from appsettings.json
    /// </summary>
    private static AppConfig LoadConfiguration()
    {
        try
        {
            if (File.Exists(ConfigPath))
            {
                var json = File.ReadAllText(ConfigPath);
                var config = JsonSerializer.Deserialize<AppConfig>(json);
                if (config != null) return config;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not load configuration: {ex.Message}");
        }
        
        // Return default configuration
        return new AppConfig
        {
            MaxSequenceLength = 2048,
            Temperature = 0.7f,
            TopP = 0.9f,
            TopK = 50,
            RepetitionPenalty = 1.1f
        };
    }
    
    /// <summary>
    /// Initializes the GPT-OSS model with ONNX Runtime
    /// </summary>
    private static async Task InitializeModel(AppConfig config)
    {
        Console.WriteLine("Initializing GPT-OSS model...");
        
        if (!Directory.Exists(ModelPath))
        {
            throw new DirectoryNotFoundException(
                $"Model directory '{ModelPath}' not found. Please download the GPT-OSS-20B ONNX model first.");
        }
        
        // Find the ONNX model file
        var modelFile = Directory.GetFiles(ModelPath, "*.onnx").FirstOrDefault();
        if (string.IsNullOrEmpty(modelFile))
        {
            throw new FileNotFoundException(
                $"No ONNX model file found in '{ModelPath}'. Please ensure the model is properly downloaded.");
        }
        
        Console.WriteLine($"Loading model: {modelFile}");
        
        // Initialize the model
        _model = new GptOssModel(modelFile, config);
        
        Console.WriteLine("Model initialized successfully!");
    }
    
    /// <summary>
    /// Main inference loop for text generation
    /// </summary>
    private static async Task RunInferenceLoop()
    {
        Console.WriteLine("\nEnter your prompt (or 'quit' to exit):");
        Console.WriteLine("Commands:");
        Console.WriteLine("  'quit' - Exit the application");
        Console.WriteLine("  'config' - Show current configuration");
        Console.WriteLine("  'help' - Show this help message");
        
        while (true)
        {
            Console.Write("\n> ");
            var input = Console.ReadLine();
            
            if (string.IsNullOrEmpty(input))
                continue;
                
            var trimmedInput = input.Trim();
            
            if (trimmedInput.ToLower() == "quit")
                break;
            else if (trimmedInput.ToLower() == "config")
                ShowConfiguration();
            else if (trimmedInput.ToLower() == "help")
                ShowHelp();
            else
            {
                try
                {
                    Console.WriteLine("Generating text...");
                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    
                    var response = await _model!.GenerateTextAsync(trimmedInput, 100);
                    
                    stopwatch.Stop();
                    Console.WriteLine($"\nResponse ({stopwatch.ElapsedMilliseconds}ms):");
                    Console.WriteLine(response);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during inference: {ex.Message}");
                }
            }
        }
    }
    
    /// <summary>
    /// Shows current configuration settings
    /// </summary>
    private static void ShowConfiguration()
    {
        Console.WriteLine("\nCurrent Configuration:");
        Console.WriteLine($"  Max Sequence Length: {_model?.Config.MaxSequenceLength ?? 2048}");
        Console.WriteLine($"  Temperature: {_model?.Config.Temperature ?? 0.7f}");
        Console.WriteLine($"  Top-P: {_model?.Config.TopP ?? 0.9f}");
        Console.WriteLine($"  Top-K: {_model?.Config.TopK ?? 50}");
        Console.WriteLine($"  Repetition Penalty: {_model?.Config.RepetitionPenalty ?? 1.1f}");
    }
    
    /// <summary>
    /// Shows help information
    /// </summary>
    private static void ShowHelp()
    {
        Console.WriteLine("\nAvailable Commands:");
        Console.WriteLine("  'quit' - Exit the application");
        Console.WriteLine("  'config' - Show current configuration");
        Console.WriteLine("  'help' - Show this help message");
        Console.WriteLine("  Any other text will be treated as a prompt for text generation");
        Console.WriteLine("\nText Generation:");
        Console.WriteLine("  Enter any text as a prompt and the model will generate a response");
        Console.WriteLine("  The model uses the current configuration settings for generation");
    }
}

/// <summary>
/// Application configuration class
/// </summary>
public class AppConfig
{
    public int MaxSequenceLength { get; set; } = 2048;
    public float Temperature { get; set; } = 0.7f;
    public float TopP { get; set; } = 0.9f;
    public int TopK { get; set; } = 50;
    public float RepetitionPenalty { get; set; } = 1.1f;
} 