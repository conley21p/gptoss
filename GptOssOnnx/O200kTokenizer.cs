using SharpToken;

namespace GptOssOnnx;

public sealed class O200kTokenizer : IDisposable
{
	private readonly GptEncoding _encoding;
	private readonly HashSet<string> _allowedSpecial;

	public int BosTokenId { get; }
	public int EosTokenId { get; }
	public int PadTokenId { get; }

	public O200kTokenizer()
	{
		_encoding = GptEncoding.GetEncoding("o200k_base");
		_allowedSpecial = new HashSet<string>
		{
			"<|startoftext|>",
			"<|endoftext|>",
			"<|return|>",
			"<|start|>",
			"<|end|>",
			"<|channel|>",
			"<|message|>",
			"<|endofprompt|>",
			"<|constrain|>",
			"<|call|>"
		};

		// Resolve special token ids by encoding them directly.
		BosTokenId = SingleTokenId("<|startoftext|>");
		EosTokenId = SingleTokenId("<|return|>");
		PadTokenId = SingleTokenId("<|endoftext|>");
	}

	private int SingleTokenId(string token)
	{
		var ids = _encoding.Encode(token, _allowedSpecial);
		return ids.Count > 0 ? ids[0] : -1;
	}

	public List<int> Encode(string text)
	{
		return _encoding.Encode(text, _allowedSpecial);
	}

	public string Decode(List<int> tokenIds)
	{
		return _encoding.Decode(tokenIds);
	}

	public List<int> AddSpecialTokens(List<int> tokenIds, bool addBos = true, bool addEos = true)
	{
		var result = new List<int>(tokenIds.Count + 2);
		if (addBos && BosTokenId >= 0) result.Add(BosTokenId);
		result.AddRange(tokenIds);
		if (addEos && EosTokenId >= 0) result.Add(EosTokenId);
		return result;
	}

	public List<int> CreateAttentionMask(List<int> tokenIds)
	{
		return tokenIds.Select(_ => 1).ToList();
	}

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

	public List<int> TruncateSequence(List<int> tokenIds, int maxLength)
	{
		return tokenIds.Count <= maxLength ? tokenIds : tokenIds.Take(maxLength).ToList();
	}

	public void Dispose()
	{
		// SharpToken's GptEncoding has no unmanaged resources; nothing to dispose.
	}
}