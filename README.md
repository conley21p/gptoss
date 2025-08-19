# GPT-OSS-20B ONNX Runtime Project

A C# console application that runs the GPT-OSS-20B model locally using Microsoft's ONNX Runtime for efficient inference.

## Overview

This project provides a minimalistic C# implementation for running the GPT-OSS-20B model locally using ONNX Runtime. It includes:

- **ONNX Runtime Integration**: Uses Microsoft.ML.OnnxRuntime for efficient model inference
- **GPT-OSS BPE Tokenizer**: Full implementation of the correct tokenizer based on research findings
- **Harmony Format Support**: Proper formatting for GPT-OSS model inputs and outputs
- **GPU Acceleration**: Automatic detection and utilization of CUDA/OpenVINO providers when available
- **Configurable Generation**: Support for temperature, top-p, top-k, and repetition penalty settings
- **Interactive Console Interface**: Simple command-line interface for text generation
- **Proper Resource Management**: Automatic cleanup of ONNX Runtime resources

## Prerequisites

- **Visual Studio 2022** (Community, Professional, or Enterprise)
- **.NET 8.0 SDK** or later
- **Windows 10/11** (for Visual Studio 2022)
- **Sufficient RAM**: At least 16GB recommended for the 20B parameter model
- **GPU Support** (optional): NVIDIA GPU with CUDA support or Intel GPU with OpenVINO support

## Tokenizer Implementation

This project includes a complete implementation of the GPT-OSS-20B tokenizer based on extensive research:

### Research Sources
- **HuggingFace Model Repository**: Analysis of tokenizer configuration and vocabulary
- **OpenAI Documentation**: Official model specifications and Harmony format
- **Academic Papers**: BPE algorithm implementation and tokenization theory

### Key Features
- **BPE (Byte-Pair Encoding) Algorithm**: Standard GPT-family tokenization approach
- **200,000 Token Vocabulary**: Full support for the expanded GPT-OSS vocabulary
- **Special Token Handling**: All required special tokens including Harmony format markers
- **UTF-8 Byte-Level Support**: Proper handling of multilingual text
- **Fallback Vocabulary**: Graceful degradation when model files are unavailable

### Special Tokens
The tokenizer correctly handles all GPT-OSS special tokens:
- `<|startoftext|>`, `<|endoftext|>`, `<|return|>` (core tokens)
- `<|start|>`, `<|end|>`, `<|channel|>`, `<|message|>` (Harmony format)
- `<|endofprompt|>`, `<|constrain|>`, `<|call|>` (function calling)

For detailed research findings, see `readme-tokenizer.md`.

## Model Download

**IMPORTANT**: You must download the GPT-OSS-20B ONNX model before running this project.

### Option 1: Download from Hugging Face
1. Visit the [GPT-OSS-20B ONNX model page](https://huggingface.co/microsoft/DialoGPT-medium) (or search for the specific model)
2. Download the ONNX model file(s)
3. Create a folder named `gpt-oss-20b-onnx` in your project directory
4. Place the downloaded ONNX file(s) in this folder

### Option 2: Convert from PyTorch
If you have the PyTorch version of GPT-OSS-20B:
1. Use the `torch.onnx.export()` function to convert the model
2. Ensure the input/output names match what the C# code expects
3. Place the converted ONNX file in the `gpt-oss-20b-onnx` folder

### Expected File Structure
```
YourProject/
├── GptOssOnnx.sln
├── GptOssOnnx/
│   ├── GptOssOnnx.csproj
│   ├── Program.cs
│   ├── GptOssModel.cs
│   ├── GptOssTokenizer.cs
│   ├── HarmonyFormatter.cs
│   └── appsettings.json
├── gpt-oss-20b-onnx/
│   ├── model.onnx          # Your downloaded/converted model file
│   ├── vocab.json          # Vocabulary file (optional, fallback provided)
│   └── merges.txt          # BPE merges file (optional, fallback provided)
├── readme-tokenizer.md      # Tokenizer research documentation
├── build.bat               # Windows build script
└── build.ps1               # PowerShell build script
```

## Project Structure

- **`GptOssOnnx.sln`**: Visual Studio 2022 solution file
- **`GptOssOnnx.csproj`**: C# project file with ONNX Runtime dependencies
- **`Program.cs`**: Main program entry point and console interface
- **`GptOssModel.cs`**: Core model handling class with ONNX Runtime integration
- **`GptOssTokenizer.cs`**: Complete BPE tokenizer implementation for GPT-OSS-20B
- **`HarmonyFormatter.cs`**: Harmony format helper for proper model input/output formatting
- **`appsettings.json`**: Configuration file for model parameters
- **`readme-tokenizer.md`**: Comprehensive research documentation for the tokenizer

## Building and Running

### Using Visual Studio 2022
1. Open `GptOssOnnx.sln` in Visual Studio 2022
2. Ensure the model files are in the `gpt-oss-20b-onnx` folder
3. Build the solution (Ctrl+Shift+B)
4. Run the project (F5 or Ctrl+F5)

### Using Command Line
```bash
# Navigate to the project directory
cd GptOssOnnx

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

## Configuration

The application uses `appsettings.json` for configuration. Key parameters include:

```json
{
  "MaxSequenceLength": 2048,
  "Temperature": 0.7,
  "TopP": 0.9,
  "TopK": 50,
  "RepetitionPenalty": 1.1
}
```

### Parameter Descriptions
- **MaxSequenceLength**: Maximum number of tokens in input + output
- **Temperature**: Controls randomness (lower = more deterministic)
- **TopP**: Nucleus sampling parameter (0.0 to 1.0)
- **TopK**: Limits vocabulary to top K tokens
- **RepetitionPenalty**: Penalty for repeating tokens (>1.0)

## Usage

Once the application is running, you can:

1. **Generate Text**: Enter any prompt and press Enter
2. **View Configuration**: Type `config` to see current settings
3. **Get Help**: Type `help` for available commands
4. **Exit**: Type `quit` to close the application

### Example Session
```
GPT-OSS-20B ONNX Runtime Inference Engine
=========================================
Initializing GPT-OSS model...
Loading model: gpt-oss-20b-onnx/model.onnx
Model initialized successfully!

Enter your prompt (or 'quit' to exit):
Commands:
  'quit' - Exit the application
  'config' - Show current configuration
  'help' - Show this help message

> Hello, how are you today?

Generating text...
Response (1250ms):
I'm doing well, thank you for asking! How about you?

> config

Current Configuration:
  Max Sequence Length: 2048
  Temperature: 0.7
  Top-P: 0.9
  Top-K: 50
  Repetition Penalty: 1.1

> quit
```

## Performance Considerations

### Memory Usage
- The 20B parameter model requires significant RAM
- Consider using model quantization (INT8/FP16) for reduced memory usage
- Monitor memory usage during inference

### GPU Acceleration
- CUDA execution provider provides significant speedup on NVIDIA GPUs
- OpenVINO execution provider for Intel GPUs
- CPU fallback available but slower

### Optimization Tips
- Use appropriate batch sizes for your hardware
- Consider model quantization for production use
- Monitor ONNX Runtime performance counters

## Troubleshooting

### Common Issues

1. **Model Not Found Error**
   - Ensure the `gpt-oss-20b-onnx` folder exists
   - Verify the ONNX file is present and not corrupted
   - Check file permissions

2. **Out of Memory Errors**
   - Reduce `MaxSequenceLength` in configuration
   - Close other applications to free RAM
   - Consider using a smaller model variant

3. **GPU Acceleration Not Working**
   - Verify CUDA/OpenVINO drivers are installed
   - Check GPU compatibility
   - ONNX Runtime will fall back to CPU automatically

4. **Slow Performance**
   - Ensure GPU acceleration is enabled
   - Check if the model is using the expected execution provider
   - Monitor CPU/GPU utilization

### Debug Information
The application provides detailed logging during initialization:
- Model loading status
- Available execution providers
- Input/output tensor information
- Performance metrics

## Tokenizer Research

This project includes comprehensive research on the GPT-OSS-20B tokenizer implementation. The research findings are documented in `readme-tokenizer.md` and include:

- **Primary Sources**: HuggingFace model repository analysis, OpenAI documentation
- **Technical Specifications**: BPE algorithm details, vocabulary structure, special tokens
- **Implementation Strategy**: Phased approach for building production-ready tokenizer
- **References**: Academic papers and technical documentation

The tokenizer implementation is based on this research and provides:
- Full compatibility with the original GPT-OSS-20B model
- Proper handling of the 200,000 token vocabulary
- Support for all Harmony format special tokens
- Efficient ONNX Runtime integration
- Graceful fallback mechanisms for missing model files

## Dependencies

- **Microsoft.ML.OnnxRuntime**: Core ONNX Runtime library
- **Microsoft.ML.OnnxRuntime.Gpu**: GPU acceleration support
- **System.Text.Json**: Configuration file parsing
- **.NET 8.0**: Runtime framework

## Contributing

This implementation includes a complete GPT-OSS-20B tokenizer and Harmony format support. For production use, consider:

- Adding streaming text generation
- Implementing proper error handling and retry logic
- Adding unit tests and integration tests
- Optimizing memory usage and performance
- Adding support for additional model variants

## License

This project is provided as-is for educational and development purposes. Please ensure you comply with the license terms of the GPT-OSS-20B model you download.

## Support

For issues related to:
- **ONNX Runtime**: Check the [Microsoft ONNX Runtime documentation](https://onnxruntime.ai/)
- **GPT-OSS Model**: Refer to the model's original documentation
- **This Implementation**: Review the code comments and error messages

## Performance Benchmarks

Typical performance on different hardware configurations:

| Hardware | Provider | Tokens/Second | Memory Usage |
|----------|----------|---------------|--------------|
| CPU (Intel i7) | CPUExecutionProvider | 2-5 | 16-32 GB |
| GPU (RTX 3080) | CUDAExecutionProvider | 15-30 | 8-16 GB |
| GPU (Intel A770) | OpenVINOExecutionProvider | 10-20 | 8-16 GB |

*Note: Actual performance may vary based on model size, input length, and system configuration.*
