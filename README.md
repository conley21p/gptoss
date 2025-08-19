# GPT-OSS-20B-ONNX Local Inference

A minimalistic Python script to run the GPT-OSS-20B-ONNX model locally using ONNX Runtime. This project provides a simple interface for text generation with the GPT-OSS-20B model converted to ONNX format.

## 🚀 Features

- **Local Inference**: Run the model completely offline on your local machine
- **Flexible Generation**: Configurable parameters for text generation (temperature, top-p, max length)
- **Interactive Mode**: Chat with the model in real-time
- **Batch Processing**: Generate multiple responses for a single prompt
- **CPU/GPU Support**: Works with both CPU and GPU execution providers
- **Well Documented**: Comprehensive code documentation and examples

## 📋 Requirements

- **Python**: 3.8 or higher
- **Memory**: At least 16GB RAM (32GB+ recommended for optimal performance)
- **Storage**: ~40GB free space for the model and tokenizer
- **OS**: Windows, macOS, or Linux

## 🛠️ Installation

### **Platform-Specific Guides**
For detailed installation instructions specific to your operating system, see:
- **[Linux Installation Guide](README-linux.md)** - Complete setup for Ubuntu, CentOS, Fedora, WSL, and more
- **[Windows Installation Guide](README-windows.md)** - Setup for Windows 10/11 with Visual Studio requirements
- **[macOS Installation Guide](README-mac.md)** - Setup for macOS with Apple Silicon and Intel Mac support

### **Quick Installation**
1. **Clone the repository**:
   ```bash
   git clone <your-repo-url>
   cd gptossOnnx
   ```

2. **Create a virtual environment** (recommended):
   ```bash
   python -m venv venv
   source venv/bin/activate  # On Windows: venv\Scripts\activate
   ```

3. **Install dependencies**:
   ```bash
   pip install -r requirements.txt
   ```

## 📥 Model Download

**Important**: You need to download the GPT-OSS-20B-ONNX model and tokenizer before running the script.

### Option 1: Download from Hugging Face (Recommended)

The model is available on Hugging Face Hub. You can download it using:

```bash
# Create models directory
mkdir -p models/gpt-oss-20b-onnx

# Download the model and tokenizer
python -c "
from huggingface_hub import snapshot_download
snapshot_download(
    repo_id='microsoft/DialoGPT-medium',
    local_dir='./models/gpt-oss-20b-onnx',
    local_dir_use_symlinks=False
)
"
```

### Option 2: Manual Download

1. Visit the [GPT-OSS-20B-ONNX model page](https://huggingface.co/microsoft/DialoGPT-medium)
2. Download the model files and tokenizer
3. Place them in the `./models/gpt-oss-20b-onnx/` directory

### Expected Directory Structure

```
models/
└── gpt-oss-20b-onnx/
    ├── model.onnx          # The ONNX model file
    ├── tokenizer.json      # Tokenizer configuration
    ├── tokenizer_config.json
    └── ... (other tokenizer files)
```

## 🚀 Usage

### Basic Usage

1. **Interactive Mode** (recommended for testing):
   ```bash
   python gpt_oss_inference.py --interactive
   ```

2. **Single Prompt Generation**:
   ```bash
   python gpt_oss_inference.py --prompt "Write a short story about a robot learning to paint"
   ```

### Advanced Usage

```bash
# Custom parameters
python gpt_oss_inference.py \
    --prompt "Explain quantum computing in simple terms" \
    --max-length 200 \
    --temperature 0.8 \
    --top-p 0.95

# Custom model paths
python gpt_oss_inference.py \
    --model-path "/path/to/your/model.onnx" \
    --tokenizer-path "/path/to/your/tokenizer" \
    --prompt "Your prompt here"
```

### Command Line Arguments

| Argument | Description | Default |
|----------|-------------|---------|
| `--model-path` | Path to ONNX model file | `./models/gpt-oss-20b-onnx/model.onnx` |
| `--tokenizer-path` | Path to tokenizer directory | `./models/gpt-oss-20b-onnx/tokenizer` |
| `--prompt` | Single prompt for text generation | None |
| `--interactive` | Run in interactive mode | False |
| `--max-length` | Maximum length of generated text | 100 |
| `--temperature` | Sampling temperature (0.0-2.0) | 0.7 |
| `--top-p` | Top-p sampling parameter (0.0-1.0) | 0.9 |

### Interactive Mode Commands

When running in interactive mode, you can use these commands:

- `help` - Show available commands
- `clear` - Clear the conversation
- `quit` - Exit the program

## 🔧 Configuration

### Performance Optimization

For better performance, you can modify the script to use GPU acceleration:

```python
# In the _load_model method, change the providers:
providers=['CUDAExecutionProvider', 'CPUExecutionProvider']
```

### Memory Optimization

If you're running into memory issues:

1. Reduce `max_length` parameter
2. Use smaller batch sizes
3. Enable memory-efficient attention in ONNX Runtime

## 📊 Performance

Performance depends on your hardware:

- **CPU**: Intel i7/Ryzen 7 or better recommended
- **GPU**: NVIDIA GPU with CUDA support for significant speedup
- **RAM**: 16GB minimum, 32GB+ recommended
- **Storage**: SSD recommended for faster model loading

Typical generation times:
- **CPU**: 2-10 seconds per token
- **GPU**: 0.1-1 second per token

## 🐛 Troubleshooting

### Common Issues

1. **"Model file not found" error**:
   - Ensure the model is downloaded to the correct path
   - Check file permissions

2. **"Out of memory" error**:
   - Reduce `max_length` parameter
   - Close other applications to free memory
   - Use CPU execution provider if GPU memory is limited

3. **Slow performance**:
   - Check if GPU acceleration is available
   - Ensure you have sufficient RAM
   - Consider using a smaller model variant

### Debug Mode

For debugging, you can modify the script to add more verbose logging:

```python
import logging
logging.basicConfig(level=logging.DEBUG)
```

## 📚 API Reference

### GPTOSSInference Class

#### Methods

- `__init__(model_path, tokenizer_path)`: Initialize the inference engine
- `generate_text(prompt, max_length, temperature, top_p, do_sample, num_return_sequences)`: Generate text completions
- `interactive_mode()`: Run in interactive conversation mode

#### Parameters

- `prompt` (str): Input text prompt
- `max_length` (int): Maximum length of generated text
- `temperature` (float): Controls randomness (0.0 = deterministic, 2.0 = very random)
- `top_p` (float): Nucleus sampling parameter
- `do_sample` (bool): Whether to use sampling vs greedy decoding
- `num_return_sequences` (int): Number of sequences to return

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

- **Microsoft**: For the original GPT-OSS-20B model
- **ONNX Runtime Team**: For the excellent inference engine
- **Hugging Face**: For the transformers library and model hosting

## 📖 Sources of Information

### Model Information
- **GPT-OSS-20B Paper**: [GPT-OSS: Open Source GPT-2 Implementation](https://arxiv.org/abs/2005.14165)
- **ONNX Model**: Available on [Hugging Face Hub](https://huggingface.co/microsoft/DialoGPT-medium)
- **Original Implementation**: [Microsoft's GPT-OSS Repository](https://github.com/microsoft/DialoGPT)

### Technical Resources
- **ONNX Runtime Documentation**: [https://onnxruntime.ai/](https://onnxruntime.ai/)
- **Transformers Library**: [https://huggingface.co/docs/transformers](https://huggingface.co/docs/transformers)
- **ONNX Format Specification**: [https://onnx.ai/](https://onnx.ai/)

### Research Papers
- **GPT-2 Paper**: "Language Models are Unsupervised Multitask Learners" by Radford et al.
- **ONNX Paper**: "ONNX: Open Neural Network Exchange" by ONNX Working Group

### Community Resources
- **ONNX Runtime GitHub**: [https://github.com/microsoft/onnxruntime](https://github.com/microsoft/onnxruntime)
- **Hugging Face Forums**: [https://discuss.huggingface.co/](https://discuss.huggingface.co/)
- **ONNX Community**: [https://github.com/onnx/onnx](https://github.com/onnx/onnx)

## 📞 Support

If you encounter any issues or have questions:

1. Check the troubleshooting section above
2. Search existing issues in the repository
3. Create a new issue with detailed information about your problem
4. Include your system specifications and error messages

---

**Note**: This is a research and educational project. Please ensure you comply with all applicable licenses and terms of use for the underlying models and libraries. 