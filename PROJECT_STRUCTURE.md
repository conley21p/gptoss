# Project Structure

This document describes the complete structure of the GPT-OSS-20B-ONNX project and explains the purpose of each file.

## 📁 File Structure

```
gptossOnnx/
├── README.md                    # Comprehensive project documentation
├── README-linux.md             # Linux/WSL installation guide
├── README-windows.md           # Windows installation guide
├── README-mac.md               # macOS installation guide
├── requirements.txt             # Python dependencies
├── gpt_oss_inference.py        # Main inference script
├── example_usage.py            # Example usage demonstrations
├── test_installation.py        # Installation verification script
├── setup.py                    # Automated setup script
├── run_interactive.bat         # Windows batch script for interactive mode
├── run_interactive.sh          # Unix/Linux/macOS script for interactive mode
├── .gitignore                  # Git ignore patterns
├── PROJECT_STRUCTURE.md        # This file
├── models/                     # Directory for model files (created by setup)
│   └── gpt-oss-20b-onnx/      # Model and tokenizer storage
├── logs/                       # Log files directory (created by setup)
├── outputs/                    # Generated outputs directory (created by setup)
└── venv/                       # Virtual environment (created by setup)
```

## 📄 File Descriptions

### Core Files

#### `gpt_oss_inference.py`
- **Main script** for running GPT-OSS-20B-ONNX inference
- **Class-based design** with `GPTOSSInference` class
- **Command-line interface** with argument parsing
- **Interactive mode** for real-time conversation
- **Configurable parameters** (temperature, top-p, max length)
- **Error handling** and graceful fallbacks
- **CPU/GPU support** through ONNX Runtime providers

#### `requirements.txt`
- **Python dependencies** with version specifications
- **Core packages**: onnxruntime, numpy, transformers
- **Optional packages**: onnxruntime-gpu for CUDA support
- **Version compatibility** for Python 3.8+

### Utility Scripts

#### `setup.py`
- **Automated setup** for the entire project
- **System requirements** checking (RAM, disk space)
- **Virtual environment** creation and management
- **Dependency installation** from requirements.txt
- **Directory structure** creation
- **User guidance** through setup process

#### `test_installation.py`
- **Installation verification** without requiring the model
- **Package import testing** for all dependencies
- **ONNX Runtime** functionality verification
- **System compatibility** checking
- **Performance provider** detection (CPU/CUDA)

#### `example_usage.py`
- **Programmatic usage** examples
- **API demonstration** for the GPTOSSInference class
- **Parameter variations** and use cases
- **Error handling** examples
- **Integration patterns** for your own code

### Convenience Scripts

#### `run_interactive.bat` (Windows)
- **One-click execution** for Windows users
- **Environment checking** before running
- **Error handling** with user-friendly messages
- **Virtual environment** reminder

#### `run_interactive.sh` (Unix/Linux/macOS)
- **One-click execution** for Unix-based systems
- **Cross-platform compatibility** (python3 vs python)
- **Executable permissions** for easy access
- **Environment validation**

### Documentation

#### `README.md`
- **Complete project overview** and features
- **Installation instructions** step-by-step
- **Model download** instructions and sources
- **Usage examples** and command-line options
- **Troubleshooting** guide and common issues
- **API reference** and parameter documentation
- **Performance optimization** tips
- **Sources and acknowledgments**

#### `PROJECT_STRUCTURE.md` (This file)
- **File organization** explanation
- **Purpose description** for each component
- **Development workflow** guidance
- **Maintenance information**

### Configuration

#### `.gitignore`
- **Version control** exclusions
- **Model files** (large binary files)
- **Virtual environments** and dependencies
- **Temporary files** and logs
- **IDE-specific** files
- **OS-specific** files

## 🔧 Development Workflow

### 1. Initial Setup
```bash
# Run the automated setup
python setup.py

# Or manually:
python -m venv venv
source venv/bin/activate  # Unix/Linux/macOS
# or venv\Scripts\activate  # Windows
pip install -r requirements.txt
```

### 2. Model Download
```bash
# Create models directory
mkdir -p models/gpt-oss-20b-onnx

# Download model and tokenizer
# (See README.md for detailed instructions)
```

### 3. Testing
```bash
# Verify installation
python test_installation.py

# Test basic functionality
python example_usage.py
```

### 4. Usage
```bash
# Interactive mode
python gpt_oss_inference.py --interactive

# Single prompt
python gpt_oss_inference.py --prompt "Your prompt here"

# Custom parameters
python gpt_oss_inference.py --prompt "Prompt" --temperature 0.8 --max-length 150
```

## 🚀 Key Features

### Core Functionality
- **Local inference** without internet dependency
- **Configurable generation** parameters
- **Interactive conversation** mode
- **Batch processing** capabilities
- **Error handling** and recovery

### Performance Features
- **CPU execution** by default
- **GPU acceleration** support (CUDA)
- **Memory optimization** options
- **Parallel execution** capabilities

### Developer Experience
- **Comprehensive documentation**
- **Example code** and usage patterns
- **Automated setup** and testing
- **Cross-platform** compatibility
- **Modular design** for easy extension

## 🔍 Maintenance

### Regular Tasks
- **Update dependencies** in requirements.txt
- **Test compatibility** with new Python versions
- **Verify model compatibility** with new ONNX Runtime versions
- **Update documentation** for new features

### Monitoring
- **Performance metrics** tracking
- **Memory usage** optimization
- **Error logging** and analysis
- **User feedback** collection

## 📚 Extension Points

The modular design allows for easy extension:

1. **New generation strategies** in the `generate_text` method
2. **Additional model formats** support
3. **Web interface** using Flask/FastAPI
4. **Batch processing** pipelines
5. **Model fine-tuning** capabilities
6. **Performance monitoring** and metrics

## 🤝 Contributing

When contributing to this project:

1. **Follow the existing** code structure and style
2. **Add tests** for new functionality
3. **Update documentation** for changes
4. **Maintain backward compatibility**
5. **Follow Python best practices**

---

This project structure provides a solid foundation for running GPT-OSS-20B-ONNX locally while maintaining code quality, documentation, and ease of use. 