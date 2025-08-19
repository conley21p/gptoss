using System.Text;
using System.Text.Json;

namespace GptOssOnnx;

/// <summary>
/// GPT-OSS-20B BPE Tokenizer Implementation
/// Based on research findings from HuggingFace model repository and OpenAI documentation
/// </summary>
public class GptOssTokenizer : IDisposable
{
    private readonly Dictionary<string, int> _vocab;
    private readonly Dictionary<int, string> _reverseVocab;
    private readonly Dictionary<string, int> _bpeMerges;
    private readonly Dictionary<string, string> _byteEncoder;
    private readonly Dictionary<string, string> _byteDecoder;
    
    // Special tokens based on research findings
    public const string StartOfText = "<|startoftext|>";
    public const string EndOfText = "<|endoftext|>";
    public const string Return = "<|return|>";
    public const string Start = "<|start|>";
    public const string End = "<|end|>";
    public const string Channel = "<|channel|>";
    public const string Message = "<|message|>";
    public const string EndOfPrompt = "<|endofprompt|>";
    public const string Constrain = "<|constrain|>";
    public const string Call = "<|call|>";
    
    // Special token IDs from research
    public const int StartOfTextId = 199998;
    public const int EndOfTextId = 199999;
    public const int ReturnId = 200002;
    public const int EndOfPromptId = 200018;
    
    public int VocabularySize => _vocab.Count;
    public int PadTokenId => EndOfTextId;
    public int EosTokenId => ReturnId;
    public int BosTokenId => StartOfTextId;
    
    public GptOssTokenizer(string modelPath)
    {
        _vocab = new Dictionary<string, int>();
        _reverseVocab = new Dictionary<int, string>();
        _bpeMerges = new Dictionary<string, int>();
        _byteEncoder = new Dictionary<string, string>();
        _byteDecoder = new Dictionary<string, string>();
        
        InitializeByteEncoder();
        LoadVocabulary(modelPath);
        LoadBpeMerges(modelPath);
    }
    
    /// <summary>
    /// Initialize byte encoder for UTF-8 byte-level tokenization
    /// </summary>
    private void InitializeByteEncoder()
    {
        // Initialize byte encoder for UTF-8 characters
        for (int i = 0; i < 256; i++)
        {
            var byteStr = ((char)i).ToString();
            _byteEncoder[byteStr] = byteStr;
            _byteDecoder[byteStr] = byteStr;
        }
    }
    
    /// <summary>
    /// Load vocabulary from model files
    /// </summary>
    private void LoadVocabulary(string modelPath)
    {
        try
        {
            var vocabPath = Path.Combine(modelPath, "vocab.json");
            if (File.Exists(vocabPath))
            {
                var vocabJson = File.ReadAllText(vocabPath);
                var vocab = JsonSerializer.Deserialize<Dictionary<string, int>>(vocabJson);
                if (vocab != null)
                {
                    _vocab.Clear();
                    _reverseVocab.Clear();
                    
                    foreach (var kvp in vocab)
                    {
                        _vocab[kvp.Key] = kvp.Value;
                        _reverseVocab[kvp.Value] = kvp.Key;
                    }
                }
            }
            else
            {
                // Fallback: Create minimal vocabulary with known special tokens
                CreateFallbackVocabulary();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not load vocabulary: {ex.Message}");
            CreateFallbackVocabulary();
        }
    }
    
    /// <summary>
    /// Create fallback vocabulary with known special tokens
    /// </summary>
    private void CreateFallbackVocabulary()
    {
        // Add special tokens first
        _vocab[StartOfText] = StartOfTextId;
        _vocab[EndOfText] = EndOfTextId;
        _vocab[Return] = ReturnId;
        _vocab[EndOfPrompt] = EndOfPromptId;
        
        // Add basic ASCII characters
        for (int i = 0; i < 128; i++)
        {
            var charStr = ((char)i).ToString();
            if (!_vocab.ContainsKey(charStr))
            {
                _vocab[charStr] = i;
            }
        }
        
        // Add common subwords and tokens
        var commonTokens = new[] { "the", "a", "an", "and", "or", "but", "in", "on", "at", "to", "for", "of", "with", "by" };
        var tokenId = 200;
        foreach (var token in commonTokens)
        {
            if (!_vocab.ContainsKey(token))
            {
                _vocab[token] = tokenId++;
            }
        }
        
        // Update reverse vocabulary
        foreach (var kvp in _vocab)
        {
            _reverseVocab[kvp.Value] = kvp.Key;
        }
    }
    
    /// <summary>
    /// Load BPE merges from model files
    /// </summary>
    private void LoadBpeMerges(string modelPath)
    {
        try
        {
            var mergesPath = Path.Combine(modelPath, "merges.txt");
            if (File.Exists(mergesPath))
            {
                var lines = File.ReadAllLines(mergesPath);
                for (int i = 0; i < lines.Length; i++)
                {
                    var parts = lines[i].Split(' ');
                    if (parts.Length == 2)
                    {
                        var merge = $"{parts[0]} {parts[1]}";
                        _bpeMerges[merge] = i;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not load BPE merges: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Tokenize text using BPE algorithm
    /// </summary>
    public List<int> Encode(string text)
    {
        if (string.IsNullOrEmpty(text))
            return new List<int>();
        
        // Convert text to UTF-8 bytes
        var bytes = Encoding.UTF8.GetBytes(text);
        var byteTokens = new List<string>();
        
        foreach (var b in bytes)
        {
            byteTokens.Add(_byteEncoder[((char)b).ToString()]);
        }
        
        // Apply BPE merges
        var tokens = ApplyBpeMerges(byteTokens);
        
        // Convert to token IDs
        var tokenIds = new List<int>();
        foreach (var token in tokens)
        {
            if (_vocab.TryGetValue(token, out var id))
            {
                tokenIds.Add(id);
            }
            else
            {
                // Handle unknown tokens by adding to vocabulary
                var newId = _vocab.Count;
                _vocab[token] = newId;
                _reverseVocab[newId] = token;
                tokenIds.Add(newId);
            }
        }
        
        return tokenIds;
    }
    
    /// <summary>
    /// Apply BPE merges to byte tokens
    /// </summary>
    private List<string> ApplyBpeMerges(List<string> byteTokens)
    {
        var tokens = new List<string>(byteTokens);
        
        while (true)
        {
            var bigram = FindBestBigram(tokens);
            if (bigram == null || !_bpeMerges.ContainsKey(bigram))
                break;
            
            // Apply merge
            var newTokens = new List<string>();
            var i = 0;
            while (i < tokens.Count - 1)
            {
                if (i < tokens.Count - 1 && $"{tokens[i]} {tokens[i + 1]}" == bigram)
                {
                    newTokens.Add(bigram);
                    i += 2;
                }
                else
                {
                    newTokens.Add(tokens[i]);
                    i++;
                }
            }
            
            if (i < tokens.Count)
                newTokens.Add(tokens[i]);
            
            tokens = newTokens;
        }
        
        return tokens;
    }
    
    /// <summary>
    /// Find the best bigram for merging
    /// </summary>
    private string? FindBestBigram(List<string> tokens)
    {
        string? bestBigram = null;
        var bestRank = int.MaxValue;
        
        for (int i = 0; i < tokens.Count - 1; i++)
        {
            var bigram = $"{tokens[i]} {tokens[i + 1]}";
            if (_bpeMerges.TryGetValue(bigram, out var rank) && rank < bestRank)
            {
                bestBigram = bigram;
                bestRank = rank;
            }
        }
        
        return bestBigram;
    }
    
    /// <summary>
    /// Decode token IDs back to text
    /// </summary>
    public string Decode(List<int> tokenIds)
    {
        if (tokenIds == null || tokenIds.Count == 0)
            return string.Empty;
        
        var tokens = new List<string>();
        foreach (var id in tokenIds)
        {
            if (_reverseVocab.TryGetValue(id, out var token))
            {
                tokens.Add(token);
            }
            else
            {
                // Handle unknown token IDs
                tokens.Add($"<unk_{id}>");
            }
        }
        
        // Convert BPE tokens back to text
        var text = string.Join("", tokens);
        
        // Clean up BPE artifacts
        text = text.Replace("</w>", " ");
        text = text.Replace("<|endoftext|>", "");
        text = text.Replace("<|startoftext|>", "");
        
        return text.Trim();
    }
    
    /// <summary>
    /// Add special tokens to input
    /// </summary>
    public List<int> AddSpecialTokens(List<int> tokenIds, bool addBos = true, bool addEos = true)
    {
        var result = new List<int>();
        
        if (addBos)
            result.Add(BosTokenId);
        
        result.AddRange(tokenIds);
        
        if (addEos)
            result.Add(EosTokenId);
        
        return result;
    }
    
    /// <summary>
    /// Create attention mask for input
    /// </summary>
    public List<int> CreateAttentionMask(List<int> tokenIds)
    {
        return tokenIds.Select(_ => 1).ToList();
    }
    
    /// <summary>
    /// Pad sequence to specified length
    /// </summary>
    public (List<int> inputIds, List<int> attentionMask) PadSequence(List<int> tokenIds, int maxLength)
    {
        var inputIds = new List<int>(tokenIds);
        var attentionMask = new List<int>(tokenIds.Select(_ => 1));
        
        while (inputIds.Count < maxLength)
        {
            inputIds.Add(PadTokenId);
            attentionMask.Add(0);
        }
        
        return (inputIds, attentionMask);
    }
    
    /// <summary>
    /// Truncate sequence to specified length
    /// </summary>
    public List<int> TruncateSequence(List<int> tokenIds, int maxLength)
    {
        if (tokenIds.Count <= maxLength)
            return tokenIds;
        
        return tokenIds.Take(maxLength).ToList();
    }
    
    /// <summary>
    /// Get token ID for a specific token
    /// </summary>
    public int GetTokenId(string token)
    {
        return _vocab.TryGetValue(token, out var id) ? id : -1;
    }
    
    /// <summary>
    /// Get token string for a specific ID
    /// </summary>
    public string GetToken(int id)
    {
        return _reverseVocab.TryGetValue(id, out var token) ? token : $"<unk_{id}>";
    }
    
    /// <summary>
    /// Check if token is special
    /// </summary>
    public bool IsSpecialToken(string token)
    {
        return token.StartsWith("<|") && token.EndsWith("|>");
    }
    
    /// <summary>
    /// Check if token ID is special
    /// </summary>
    public bool IsSpecialTokenId(int id)
    {
        var token = GetToken(id);
        return IsSpecialToken(token);
    }
    
    public void Dispose()
    {
        _vocab.Clear();
        _reverseVocab.Clear();
        _bpeMerges.Clear();
        _byteEncoder.Clear();
        _byteDecoder.Clear();
    }
} 