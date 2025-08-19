using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Text.Json;

namespace GptOssOnnx;

/// <summary>
/// Handles GPT-OSS model operations including tokenization and text generation
/// </summary>
public class GptOssModel : IDisposable
{
    private readonly InferenceSession _session;
    private readonly AppConfig _config;
    private readonly O200kTokenizer _tokenizer;
    
    public AppConfig Config => _config;
    
    public GptOssModel(string modelPath, AppConfig config)
    {
        _config = config;
        
        // Initialize ONNX Runtime session
        var options = CreateSessionOptions();
        _session = new InferenceSession(modelPath, options);
        
        // Initialize o200k_base tokenizer
        _tokenizer = new O200kTokenizer();
        
        Console.WriteLine($"Model loaded successfully from: {modelPath}");
        Console.WriteLine($"Input names: {string.Join(", ", _session.InputNames)}");
        Console.WriteLine($"Output names: {string.Join(", ", _session.OutputNames)}");
        // Tokenizer initialized (o200k_base)
    }
    
    /// <summary>
    /// Creates ONNX Runtime session options with GPU acceleration if available
    /// </summary>
    private SessionOptions CreateSessionOptions()
    {
        var options = new SessionOptions
        {
            LogSeverityLevel = OrtLoggingLevel.ORT_LOGGING_LEVEL_WARNING,
            GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL
        };
        
        try
        {
            var anyAccelerator = false;
            try
            {
                options.AppendExecutionProvider_CUDA();
                Console.WriteLine("GPU acceleration enabled (CUDA)");
                anyAccelerator = true;
            }
            catch { /* CUDA not available */ }

            try
            {
                options.AppendExecutionProvider_OpenVINO();
                Console.WriteLine("Acceleration enabled (OpenVINO)");
                anyAccelerator = true;
            }
            catch { /* OpenVINO not available */ }

            if (!anyAccelerator)
            {
                Console.WriteLine("Using CPU execution provider");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not configure execution providers: {ex.Message}");
            Console.WriteLine("Falling back to CPU execution");
        }
        
        return options;
    }
    

    
    /// <summary>
    /// Tokenizes input text into token IDs using GPT-OSS tokenizer
    /// </summary>
    public int[] Tokenize(string text)
    {
        // Use the GPT-OSS tokenizer for proper tokenization
        var tokenIds = _tokenizer.Encode(text);
        
        // Add special tokens as required by the model
        var tokensWithSpecial = _tokenizer.AddSpecialTokens(tokenIds, addBos: true, addEos: true);
        
        return tokensWithSpecial.ToArray();
    }
    
    /// <summary>
    /// Decodes token IDs back to text using GPT-OSS tokenizer
    /// </summary>
    public string DecodeTokens(int[] tokenIds)
    {
        // Use the GPT-OSS tokenizer for proper decoding
        return _tokenizer.Decode(tokenIds.ToList());
    }
    
    /// <summary>
    /// Generates text using the loaded model with Harmony format
    /// </summary>
    public async Task<string> GenerateTextAsync(string prompt, int maxNewTokens = 100)
    {
        // Format prompt in Harmony format
        var harmonyPrompt = HarmonyFormatter.CreateSimplePrompt(prompt);
        var inputTokens = Tokenize(harmonyPrompt);
        
        // Ensure input doesn't exceed maximum sequence length
        if (inputTokens.Length > _config.MaxSequenceLength)
        {
            inputTokens = inputTokens.Take(_config.MaxSequenceLength).ToArray();
        }
        
        var generatedTokens = new List<int>(inputTokens);
        
        for (int i = 0; i < maxNewTokens; i++)
        {
            // Prepare input tensor
            var inputShape = new int[] { 1, generatedTokens.Count };
            var inputTensor = new DenseTensor<int>(generatedTokens.ToArray(), inputShape);
            
            // Create input container
            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor("input_ids", inputTensor)
            };
            
            // Run inference
            using var results = _session.Run(inputs);
            
            // Get logits from output
            var logits = results.First().AsTensor<float>();
            
            // Get next token (simplified sampling)
            var nextToken = SampleNextToken(logits, generatedTokens);
            
            if (nextToken == _tokenizer.EosTokenId)
                break;
                
            generatedTokens.Add(nextToken);
        }
        
        // Decode the generated tokens
        var generatedText = DecodeTokens(generatedTokens.Skip(inputTokens.Length).ToArray());
        
        // Extract the actual response from Harmony format
        return HarmonyFormatter.ExtractGeneratedText(generatedText);
    }
    
    /// <summary>
    /// Samples the next token from the model's output logits
    /// </summary>
    private int SampleNextToken(Tensor<float> logits, List<int> previousTokens)
    {
        // Get the last token's logits
        var lastTokenLogits = new float[logits.Dimensions[1]];
        for (int i = 0; i < lastTokenLogits.Length; i++)
        {
            lastTokenLogits[i] = logits[0, logits.Dimensions[0] - 1, i];
        }
        
        // Apply repetition penalty
        if (_config.RepetitionPenalty != 1.0f)
        {
            foreach (var token in previousTokens)
            {
                if (token < lastTokenLogits.Length)
                {
                    lastTokenLogits[token] /= _config.RepetitionPenalty;
                }
            }
        }
        
        // Apply temperature
        if (_config.Temperature != 1.0f)
        {
            for (int i = 0; i < lastTokenLogits.Length; i++)
            {
                lastTokenLogits[i] /= _config.Temperature;
            }
        }
        
        // Convert to probabilities using softmax
        var probabilities = Softmax(lastTokenLogits);
        
        // Top-k sampling
        if (_config.TopK > 0 && _config.TopK < probabilities.Length)
        {
            var topKIndices = probabilities
                .Select((p, i) => new { Probability = p, Index = i })
                .OrderByDescending(x => x.Probability)
                .Take(_config.TopK)
                .Select(x => x.Index)
                .ToArray();
                
            var topKProbabilities = new float[probabilities.Length];
            for (int i = 0; i < topKIndices.Length; i++)
            {
                topKProbabilities[topKIndices[i]] = probabilities[topKIndices[i]];
            }
            probabilities = topKProbabilities;
        }
        
        // Top-p (nucleus) sampling
        if (_config.TopP < 1.0f)
        {
            var sortedProbs = probabilities
                .Select((p, i) => new { Probability = p, Index = i })
                .OrderByDescending(x => x.Probability)
                .ToArray();
                
            var cumulativeProb = 0.0f;
            var cutoffIndex = 0;
            
            for (int i = 0; i < sortedProbs.Length; i++)
            {
                cumulativeProb += sortedProbs[i].Probability;
                if (cumulativeProb >= _config.TopP)
                {
                    cutoffIndex = i + 1;
                    break;
                }
            }
            
            // Zero out probabilities below cutoff
            for (int i = cutoffIndex; i < sortedProbs.Length; i++)
            {
                probabilities[sortedProbs[i].Index] = 0.0f;
            }
        }
        
        // Sample from the distribution
        var random = new Random();
        var randomValue = (float)random.NextDouble();
        var cumulative = 0.0f;
        
        for (int i = 0; i < probabilities.Length; i++)
        {
            cumulative += probabilities[i];
            if (cumulative >= randomValue)
            {
                return i;
            }
        }
        
        // Fallback to highest probability token
        return probabilities
            .Select((p, i) => new { Probability = p, Index = i })
            .OrderByDescending(x => x.Probability)
            .First().Index;
    }
    
    /// <summary>
    /// Applies softmax to convert logits to probabilities
    /// </summary>
    private float[] Softmax(float[] logits)
    {
        var maxLogit = logits.Max();
        var expLogits = logits.Select(l => Math.Exp(l - maxLogit)).ToArray();
        var sumExp = expLogits.Sum();
        var floats = new float[expLogits.Length];
        for (int i = 0; i < expLogits.Length; i++)
        {
            floats[i] = (float)(expLogits[i] / sumExp);
        }
        return floats;
    }
    
    public void Dispose()
    {
        _session?.Dispose();
        _tokenizer?.Dispose();
    }
} 