# macOS Installation Guide for GPT-OSS-20B-ONNX

This guide provides detailed installation instructions for running GPT-OSS-20B-ONNX on macOS systems, including Apple Silicon (M1/M2) and Intel Macs.

## 🍎 Supported macOS Versions

- **macOS Monterey** (12.0) and later
- **macOS Big Sur** (11.0) and later
- **macOS Catalina** (10.15) and later
- **Apple Silicon Macs** (M1, M1 Pro, M1 Max, M2, M2 Pro, M2 Max)
- **Intel Macs** (x86_64 architecture)

## 📋 System Requirements

### Minimum Requirements
- **RAM**: 16GB (32GB+ recommended)
- **Storage**: 40GB free space (SSD recommended)
- **macOS**: 10.15 Catalina or later
- **Python**: 3.8 or higher

### Recommended Requirements
- **RAM**: 32GB or more
- **Storage**: 100GB+ free space (NVMe SSD recommended)
- **CPU**: Apple M1/M2 series or Intel i7/Ryzen 7 or better
- **GPU**: Apple Silicon GPU or NVIDIA GPU with CUDA support (optional)

## 🚀 Installation Methods

### Method 1: Automated Setup (Recommended)

1. **Clone the repository**:
   ```bash
   git clone <your-repo-url>
   cd gptossOnnx
   ```

2. **Run the automated setup**:
   ```bash
   python3 setup.py
   ```

3. **Follow the prompts** to create a virtual environment and install dependencies

### Method 2: Manual Installation

#### Step 1: Prerequisites Installation

1. **Install Homebrew** (if not already installed):
   ```bash
   /bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
   ```

2. **Install Xcode Command Line Tools**:
   ```bash
   xcode-select --install
   ```

3. **Install Python 3.8+**:
   ```bash
   brew install python@3.11
   brew link python@3.11
   ```

4. **Verify Python installation**:
   ```bash
   python3 --version
   pip3 --version
   ```

#### Step 2: System Environment Setup

1. **Add Homebrew to PATH** (if needed):
   ```bash
   echo 'export PATH="/opt/homebrew/bin:$PATH"' >> ~/.zshrc
   source ~/.zshrc
   ```

2. **Create project directory**:
   ```bash
   mkdir ~/gptossOnnx
   cd ~/gptossOnnx
   ```

#### Step 3: Python Environment Setup

1. **Create virtual environment**:
   ```bash
   python3 -m venv venv
   ```

2. **Activate virtual environment**:
   ```bash
   source venv/bin/activate
   ```

3. **Upgrade pip and setuptools**:
   ```bash
   pip install --upgrade pip setuptools wheel
   ```

#### Step 4: Install Dependencies

1. **Install system dependencies**:
   ```bash
   # Install OpenBLAS and LAPACK
   brew install openblas lapack
   
   # Install other dependencies
   brew install cmake pkg-config
   ```

2. **Set environment variables for BLAS/LAPACK**:
   ```bash
   export LDFLAGS="-L/opt/homebrew/opt/openblas/lib"
   export CPPFLAGS="-I/opt/homebrew/opt/openblas/include"
   export PKG_CONFIG_PATH="/opt/homebrew/opt/openblas/lib/pkgconfig"
   ```

3. **Install Python packages**:
   ```bash
   pip install -r requirements.txt
   ```

## 🍎 Apple Silicon (M1/M2) Specific Setup

### Optimizations for Apple Silicon

1. **Install Rosetta 2** (for x86_64 compatibility):
   ```bash
   softwareupdate --install-rosetta
   ```

2. **Use native ARM64 packages when possible**:
   ```bash
   # Check architecture
   uname -m
   # Should show: arm64
   
   # Install ARM64-specific packages
   arch -arm64 pip install -r requirements.txt
   ```

3. **Optimize for M1/M2 performance**:
   ```bash
   # Set environment variables for optimal performance
   export OPENBLAS_NUM_THREADS=8
   export OMP_NUM_THREADS=8
   export VECLIB_MAXIMUM_THREADS=8
   ```

### Apple Silicon GPU Acceleration

1. **Install Metal Performance Shaders**:
   ```bash
   # Metal support is built into macOS
   # No additional installation needed
   ```

2. **Verify Metal support**:
   ```bash
   # Check Metal device capabilities
   system_profiler SPDisplaysDataType
   ```

## 🔧 GPU Support (Optional)

### NVIDIA GPU with CUDA (Intel Macs only)

**Note**: CUDA is not supported on Apple Silicon Macs. Use Metal Performance Shaders instead.

1. **Install NVIDIA drivers** (if available for your Mac):
   - Download from [NVIDIA Driver Downloads](https://www.nvidia.com/Download/index.aspx)
   - Install the appropriate driver for your GPU

2. **Install CUDA Toolkit**:
   ```bash
   # Download from NVIDIA website
   # Choose macOS → x86_64 → 10.15+ → pkg
   # Install the downloaded package
   ```

3. **Install cuDNN** (requires NVIDIA developer account):
   ```bash
   # Download and install cuDNN from NVIDIA website
   sudo cp cuda/include/cudnn*.h /usr/local/cuda/include
   sudo cp cuda/lib64/libcudnn* /usr/local/cuda/lib64
   sudo chmod a+r /usr/local/cuda/include/cudnn*.h /usr/local/cuda/lib64/libcudnn*
   ```

4. **Install GPU-enabled ONNX Runtime**:
   ```bash
   pip uninstall onnxruntime
   pip install onnxruntime-gpu
   ```

### Apple Silicon GPU with Metal

1. **Install Metal-enabled ONNX Runtime**:
   ```bash
   pip install onnxruntime-silicon
   ```

2. **Verify Metal support**:
   ```bash
   python3 -c "
   import onnxruntime as ort
   print('Available providers:', ort.get_available_providers())
   "
   ```

## 📦 Model Download

### Option 1: Using Hugging Face Hub

1. **Install huggingface-hub**:
   ```bash
   pip install huggingface-hub
   ```

2. **Download the model**:
   ```bash
   mkdir -p models/gpt-oss-20b-onnx
   python3 -c "
   from huggingface_hub import snapshot_download
   snapshot_download(
       repo_id='microsoft/DialoGPT-medium',
       local_dir='./models/gpt-oss-20b-onnx',
       local_dir_use_symlinks=False
   )
   "
   ```

### Option 2: Manual Download

1. **Create models directory**:
   ```bash
   mkdir -p models/gpt-oss-20b-onnx
   cd models/gpt-oss-20b-onnx
   ```

2. **Download model files** from Hugging Face Hub manually

3. **Verify file structure**:
   ```bash
   ls -la
   # Should include: model.onnx, tokenizer.json, tokenizer_config.json, etc.
   ```

## 🧪 Testing Installation

1. **Run installation test**:
   ```bash
   python3 test_installation.py
   ```

2. **Test basic functionality**:
   ```bash
   python3 example_usage.py
   ```

3. **Test interactive mode**:
   ```bash
   python3 gpt_oss_inference.py --interactive
   ```

## 🚀 Usage Examples

### Basic Usage

```bash
# Activate virtual environment
source venv/bin/activate

# Interactive mode
python3 gpt_oss_inference.py --interactive

# Single prompt
python3 gpt_oss_inference.py --prompt "Write a haiku about macOS"

# Custom parameters
python3 gpt_oss_inference.py \
    --prompt "Explain Apple Silicon architecture" \
    --max-length 150 \
    --temperature 0.8 \
    --top-p 0.95
```

### Using Convenience Scripts

```bash
# Make script executable (if not already)
chmod +x run_interactive.sh

# Run interactive mode
./run_interactive.sh
```

## 🐛 Troubleshooting

### Common Issues

#### 1. **"Permission denied" errors**
```bash
# Fix file permissions
chmod +x run_interactive.sh
chmod +x setup.py
chmod +x test_installation.py
```

#### 2. **"Module not found" errors**
```bash
# Ensure virtual environment is activated
source venv/bin/activate

# Reinstall dependencies
pip install -r requirements.txt
```

#### 3. **"Out of memory" errors**
```bash
# Check available memory
vm_stat

# Reduce max_length parameter
python3 gpt_oss_inference.py --prompt "Your prompt" --max-length 50
```

#### 4. **ONNX Runtime errors**
```bash
# Check ONNX Runtime installation
python3 -c "import onnxruntime; print(onnxruntime.__version__)"

# Reinstall ONNX Runtime
pip uninstall onnxruntime onnxruntime-gpu onnxruntime-silicon
pip install onnxruntime
```

#### 5. **Homebrew path issues**
```bash
# Check Homebrew installation
brew --version

# Fix PATH issues
echo 'export PATH="/opt/homebrew/bin:$PATH"' >> ~/.zshrc
source ~/.zshrc
```

### Performance Issues

#### 1. **Slow inference**
```bash
# Check CPU usage
top

# Check if GPU is being used
system_profiler SPDisplaysDataType

# Optimize ONNX Runtime settings in the script
```

#### 2. **High memory usage**
```bash
# Monitor memory usage
vm_stat
top -l 1 | grep PhysMem

# Reduce batch size and max_length parameters
```

### macOS-Specific Issues

#### 1. **Gatekeeper security**
```bash
# Allow execution of scripts
chmod +x *.sh *.py

# If blocked by Gatekeeper, right-click and select "Open"
```

#### 2. **Python version conflicts**
```bash
# Check which Python is being used
which python3
python3 --version

# Use specific Python version
/opt/homebrew/bin/python3.11 -m venv venv
```

#### 3. **Xcode command line tools**
```bash
# Reinstall Xcode command line tools
sudo rm -rf /Library/Developer/CommandLineTools
xcode-select --install
```

## 🔧 Advanced Configuration

### Environment Variables

```bash
# Add to ~/.zshrc or ~/.bash_profile
export OPENBLAS_NUM_THREADS=8
export OMP_NUM_THREADS=8
export VECLIB_MAXIMUM_THREADS=8
export ONNXRUNTIME_PROVIDER_CUDA=1  # For Intel Macs with NVIDIA GPU
export CUDA_VISIBLE_DEVICES=0
```

### ONNX Runtime Optimization

```bash
# Install additional optimization packages
pip install onnx onnxoptimizer

# Enable graph optimization in the script
session_options.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_ALL
```

### macOS Performance Tuning

1. **Disable unnecessary services**:
   ```bash
   # Disable Spotlight indexing for project directory
   sudo mdutil -i off /path/to/your/project
   
   # Re-enable when needed
   sudo mdutil -i on /path/to/your/project
   ```

2. **Optimize swap usage**:
   ```bash
   # Check swap usage
   vm_stat | grep "Swap"
   
   # macOS automatically manages swap, but you can monitor it
   ```

3. **Power management**:
   ```bash
   # Check power source
   pmset -g batt
   
   # Set high performance mode (if available)
   sudo pmset -c highpower 1
   ```

## 📊 Performance Benchmarks

### Expected Performance (CPU)

| Hardware | Tokens/Second | Memory Usage |
|----------|---------------|--------------|
| Intel i7-10700K | 2-5 | 8-12 GB |
| AMD Ryzen 7 5800X | 3-6 | 8-12 GB |
| Apple M1 | 4-8 | 6-10 GB |
| Apple M2 | 5-10 | 6-10 GB |

### Expected Performance (GPU)

| Hardware | Tokens/Second | Memory Usage |
|----------|---------------|--------------|
| Apple M1 GPU | 15-40 | 4-6 GB |
| Apple M2 GPU | 20-50 | 4-6 GB |
| RTX 3060 (Intel Mac) | 20-50 | 6-8 GB |
| RTX 3080 (Intel Mac) | 40-100 | 6-8 GB |

## 🔍 Monitoring and Debugging

### System Monitoring

```bash
# Monitor system resources
top
htop  # Install with: brew install htop
iostat  # Install with: brew install sysstat
```

### Logging

```bash
# Enable debug logging
export ONNXRUNTIME_LOG_LEVEL=1

# Check ONNX Runtime logs
ls -la ~/.onnxruntime/logs/
tail -f ~/.onnxruntime/logs/*
```

### Profiling

```bash
# Profile Python performance
python3 -m cProfile -o profile.stats gpt_oss_inference.py --prompt "test"

# Analyze profile
python3 -c "
import pstats
p = pstats.Stats('profile.stats')
p.sort_stats('cumulative').print_stats(20)
"
```

## 🛠️ Build from Source (Advanced)

### Prerequisites

1. **Install build tools**:
   ```bash
   brew install cmake ninja pkg-config
   brew install llvm  # For better compiler support
   ```

2. **Install additional dependencies**:
   ```bash
   brew install protobuf flatbuffers
   ```

### Building ONNX Runtime

```bash
# Clone ONNX Runtime
git clone --recursive https://github.com/Microsoft/onnxruntime.git
cd onnxruntime

# Configure build for macOS
./build.sh --config RelWithDebInfo --build_shared_lib --parallel --use_coreml

# Build
./build.sh --config RelWithDebInfo --build_shared_lib --parallel --use_coreml
```

### Building Python Wheels

```bash
# Build Python wheel
./build.sh --config RelWithDebInfo --build_shared_lib --parallel --use_coreml --build_wheel

# Install built wheel
pip install build/macOS/RelWithDebInfo/dist/onnxruntime-*.whl
```

## 📚 Additional Resources

### macOS-Specific Documentation
- [macOS Developer Documentation](https://developer.apple.com/macos/)
- [Homebrew Documentation](https://docs.brew.sh/)
- [Apple Silicon Developer Resources](https://developer.apple.com/silicon/)

### Performance Tuning
- [macOS Performance](https://support.apple.com/en-us/HT201250)
- [ONNX Runtime Performance](https://onnxruntime.ai/docs/performance/)
- [Metal Performance Shaders](https://developer.apple.com/metal/)

### Community Support
- [Apple Developer Forums](https://developer.apple.com/forums/)
- [Stack Overflow](https://stackoverflow.com/questions/tagged/macos)
- [ONNX Runtime GitHub Issues](https://github.com/microsoft/onnxruntime/issues)

## 🔧 System Preferences

### Security & Privacy

1. **Allow apps from identified developers**:
   - System Preferences → Security & Privacy → General
   - Click "Allow Anyway" for blocked applications

2. **Full Disk Access** (if needed):
   - System Preferences → Security & Privacy → Privacy → Full Disk Access
   - Add Terminal or your IDE

### Energy Saver

1. **Optimize for performance**:
   - System Preferences → Energy Saver
   - Uncheck "Put hard disks to sleep when possible"
   - Check "Prevent computer from sleeping automatically when the display is off"

### Network

1. **Firewall settings**:
   - System Preferences → Security & Privacy → Firewall
   - Click "Firewall Options" and add Python to allowed applications

## 🚨 Security Considerations

### Code Signing

```bash
# Check if Python is code signed
codesign -dv /usr/bin/python3

# Sign your scripts (optional)
codesign --force --deep --sign - your_script.py
```

### FileVault

1. **Enable FileVault** for disk encryption:
   - System Preferences → Security & Privacy → FileVault
   - Click "Turn On FileVault"

2. **Secure your project directory**:
   - Consider placing sensitive models in encrypted disk images

---

**Note**: This guide assumes you have basic macOS knowledge. If you encounter issues, try the automated setup script first (`python3 setup.py`), which handles most macOS-specific complexities automatically. 