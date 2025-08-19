# Windows Installation Guide for GPT-OSS-20B-ONNX

This guide provides detailed installation instructions for running GPT-OSS-20B-ONNX on Windows systems, including build requirements and troubleshooting.

## 🪟 Supported Windows Versions

- **Windows 10** (version 1903 or later)
- **Windows 11** (all versions)
- **Windows Server 2019** and later
- **Windows Server 2022**

## 📋 System Requirements

### Minimum Requirements
- **RAM**: 16GB (32GB+ recommended)
- **Storage**: 40GB free space (SSD recommended)
- **CPU**: x64 architecture with AVX2 support
- **Python**: 3.8 or higher
- **Windows**: 10 version 1903 or later

### Recommended Requirements
- **RAM**: 32GB or more
- **Storage**: 100GB+ free space (NVMe SSD recommended)
- **CPU**: Intel i7/Ryzen 7 or better
- **GPU**: NVIDIA GPU with CUDA support (optional but recommended)

## 🚀 Installation Methods

### Method 1: Automated Setup (Recommended)

1. **Clone the repository**:
   ```cmd
   git clone <your-repo-url>
   cd gptossOnnx
   ```

2. **Run the automated setup**:
   ```cmd
   python setup.py
   ```

3. **Follow the prompts** to create a virtual environment and install dependencies

### Method 2: Manual Installation

#### Step 1: Prerequisites Installation

1. **Install Python 3.8+**:
   - Download from [python.org](https://www.python.org/downloads/)
   - **Important**: Check "Add Python to PATH" during installation
   - Verify installation:
     ```cmd
     python --version
     pip --version
     ```

2. **Install Git**:
   - Download from [git-scm.com](https://git-scm.com/download/win)
   - Use default settings during installation

3. **Install Visual Studio Build Tools** (Required for some packages):
   - Download [Visual Studio Build Tools](https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022)
   - Install with "C++ build tools" workload
   - Or install [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) with C++ workload

#### Step 2: System Environment Setup

1. **Open Command Prompt as Administrator** and set execution policy:
   ```cmd
   Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
   ```

2. **Verify PATH environment**:
   ```cmd
   echo %PATH%
   # Should include Python and pip paths
   ```

3. **Create project directory**:
   ```cmd
   mkdir C:\gptossOnnx
   cd C:\gptossOnnx
   ```

#### Step 3: Python Environment Setup

1. **Create virtual environment**:
   ```cmd
   python -m venv venv
   ```

2. **Activate virtual environment**:
   ```cmd
   venv\Scripts\activate
   ```

3. **Upgrade pip and setuptools**:
   ```cmd
   python -m pip install --upgrade pip setuptools wheel
   ```

#### Step 4: Install Dependencies

1. **Install Microsoft Visual C++ Redistributable**:
   - Download from [Microsoft](https://aka.ms/vs/17/release/vc_redist.x64.exe)
   - Install the downloaded file

2. **Install Python packages**:
   ```cmd
   pip install -r requirements.txt
   ```

## 🔧 GPU Support (Optional)

### NVIDIA GPU with CUDA

1. **Install NVIDIA Drivers**:
   - Download from [NVIDIA Driver Downloads](https://www.nvidia.com/Download/index.aspx)
   - Install the appropriate driver for your GPU

2. **Install CUDA Toolkit**:
   - Download from [NVIDIA CUDA Downloads](https://developer.nvidia.com/cuda-downloads)
   - Choose Windows → x86_64 → 10/11 → exe (local)
   - Install with default settings

3. **Install cuDNN** (requires NVIDIA developer account):
   - Download from [NVIDIA cuDNN](https://developer.nvidia.com/cudnn)
   - Extract and copy files to CUDA installation directory:
     ```cmd
     xcopy /E /I cudnn-* cuda
     ```

4. **Set environment variables**:
   ```cmd
   setx CUDA_PATH "C:\Program Files\NVIDIA GPU Computing Toolkit\CUDA\v11.8"
   setx CUDA_PATH_V11_8 "C:\Program Files\NVIDIA GPU Computing Toolkit\CUDA\v11.8"
   setx PATH "%PATH%;C:\Program Files\NVIDIA GPU Computing Toolkit\CUDA\v11.8\bin"
   setx PATH "%PATH%;C:\Program Files\NVIDIA GPU Computing Toolkit\CUDA\v11.8\libnvvp"
   ```

5. **Install GPU-enabled ONNX Runtime**:
   ```cmd
   pip uninstall onnxruntime
   pip install onnxruntime-gpu
   ```

### AMD GPU with DirectML

1. **Install DirectML-enabled ONNX Runtime**:
   ```cmd
   pip install onnxruntime-directml
   ```

2. **Verify DirectML support**:
   ```cmd
   python -c "
   import onnxruntime as ort
   print('Available providers:', ort.get_available_providers())
   "
   ```

## 📦 Model Download

### Option 1: Using Hugging Face Hub

1. **Install huggingface-hub**:
   ```cmd
   pip install huggingface-hub
   ```

2. **Download the model**:
   ```cmd
   mkdir models\gpt-oss-20b-onnx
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

1. **Create models directory**:
   ```cmd
   mkdir models\gpt-oss-20b-onnx
   cd models\gpt-oss-20b-onnx
   ```

2. **Download model files** from Hugging Face Hub manually

3. **Verify file structure**:
   ```cmd
   dir
   # Should include: model.onnx, tokenizer.json, tokenizer_config.json, etc.
   ```

## 🧪 Testing Installation

1. **Run installation test**:
   ```cmd
   python test_installation.py
   ```

2. **Test basic functionality**:
   ```cmd
   python example_usage.py
   ```

3. **Test interactive mode**:
   ```cmd
   python gpt_oss_inference.py --interactive
   ```

## 🚀 Usage Examples

### Basic Usage

```cmd
# Activate virtual environment
venv\Scripts\activate

# Interactive mode
python gpt_oss_inference.py --interactive

# Single prompt
python gpt_oss_inference.py --prompt "Write a haiku about Windows"

# Custom parameters
python gpt_oss_inference.py --prompt "Explain Windows development" --max-length 150 --temperature 0.8 --top-p 0.95
```

### Using Convenience Scripts

```cmd
# Run interactive mode
run_interactive.bat
```

## 🐛 Troubleshooting

### Common Issues

#### 1. **"python is not recognized" error**
```cmd
# Check if Python is in PATH
echo %PATH%

# Reinstall Python with "Add to PATH" checked
# Or manually add Python to PATH:
setx PATH "%PATH%;C:\Users\%USERNAME%\AppData\Local\Programs\Python\Python39"
```

#### 2. **"pip is not recognized" error**
```cmd
# Install pip manually
python -m ensurepip --default-pip

# Or upgrade pip
python -m pip install --upgrade pip
```

#### 3. **"Microsoft Visual C++ 14.0 is required" error**
```cmd
# Install Visual Studio Build Tools
# Download from: https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022
# Install with "C++ build tools" workload
```

#### 4. **"Module not found" errors**
```cmd
# Ensure virtual environment is activated
venv\Scripts\activate

# Reinstall dependencies
pip install -r requirements.txt
```

#### 5. **"Out of memory" errors**
```cmd
# Check available memory
wmic computersystem get TotalPhysicalMemory

# Reduce max_length parameter
python gpt_oss_inference.py --prompt "Your prompt" --max-length 50
```

#### 6. **ONNX Runtime errors**
```cmd
# Check ONNX Runtime installation
python -c "import onnxruntime; print(onnxruntime.__version__)"

# Reinstall ONNX Runtime
pip uninstall onnxruntime onnxruntime-gpu
pip install onnxruntime
```

#### 7. **CUDA/GPU issues**
```cmd
# Check NVIDIA driver
nvidia-smi

# Check CUDA installation
nvcc --version

# Check GPU availability in ONNX Runtime
python -c "
import onnxruntime as ort
print('Available providers:', ort.get_available_providers())
"
```

### Performance Issues

#### 1. **Slow inference**
```cmd
# Check CPU usage
tasklist /fi "imagename eq python.exe"

# Check if GPU is being used
nvidia-smi

# Optimize ONNX Runtime settings in the script
```

#### 2. **High memory usage**
```cmd
# Monitor memory usage
tasklist /fi "imagename eq python.exe" /fo table

# Reduce batch size and max_length parameters
```

### Windows-Specific Issues

#### 1. **Path length limitations**
```cmd
# Enable long path support (Windows 10 1607+)
reg add "HKLM\SYSTEM\CurrentControlSet\Control\FileSystem" /v "LongPathsEnabled" /t REG_DWORD /d 1 /f

# Or use shorter paths for project
cd C:\gpt
```

#### 2. **Antivirus interference**
```cmd
# Add project directory to antivirus exclusions
# Temporarily disable real-time protection during installation
```

#### 3. **PowerShell execution policy**
```cmd
# Check execution policy
Get-ExecutionPolicy

# Set execution policy for current user
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

## 🔧 Advanced Configuration

### Environment Variables

```cmd
# Set environment variables (add to System Properties > Environment Variables)
setx ONNXRUNTIME_PROVIDER_CUDA 1
setx CUDA_VISIBLE_DEVICES 0
setx OMP_NUM_THREADS 8
```

### ONNX Runtime Optimization

```cmd
# Install additional optimization packages
pip install onnx onnxoptimizer

# Enable graph optimization in the script
session_options.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_ALL
```

### Windows Performance Tuning

1. **Disable unnecessary services**:
   ```cmd
   # Run as Administrator
   services.msc
   # Disable: Superfetch, Windows Search, Windows Update (temporarily)
   ```

2. **Optimize virtual memory**:
   ```cmd
   # System Properties > Advanced > Performance Settings > Advanced > Virtual Memory
   # Set custom size: Initial 16384 MB, Maximum 32768 MB
   ```

3. **Power plan optimization**:
   ```cmd
   # Control Panel > Power Options > High Performance
   ```

## 📊 Performance Benchmarks

### Expected Performance (CPU)

| Hardware | Tokens/Second | Memory Usage |
|----------|---------------|--------------|
| Intel i7-10700K | 2-5 | 8-12 GB |
| AMD Ryzen 7 5800X | 3-6 | 8-12 GB |
| Intel i9-12900K | 4-8 | 8-12 GB |

### Expected Performance (GPU)

| Hardware | Tokens/Second | Memory Usage |
|----------|---------------|--------------|
| RTX 3060 | 20-50 | 6-8 GB |
| RTX 3080 | 40-100 | 6-8 GB |
| RTX 4090 | 80-200 | 6-8 GB |

## 🔍 Monitoring and Debugging

### System Monitoring

```cmd
# Monitor system resources
taskmgr
perfmon
nvidia-smi -l 1  # GPU monitoring
```

### Logging

```cmd
# Enable debug logging
set ONNXRUNTIME_LOG_LEVEL=1

# Check ONNX Runtime logs
dir %USERPROFILE%\.onnxruntime\logs\
```

### Profiling

```cmd
# Profile Python performance
python -m cProfile -o profile.stats gpt_oss_inference.py --prompt "test"

# Analyze profile
python -c "
import pstats
p = pstats.Stats('profile.stats')
p.sort_stats('cumulative').print_stats(20)
"
```

## 🛠️ Build from Source (Advanced)

### Prerequisites

1. **Install Visual Studio 2022** with:
   - C++ CMake tools
   - Windows 10/11 SDK
   - CMake tools for Visual Studio

2. **Install additional tools**:
   ```cmd
   # Install vcpkg for C++ dependencies
   git clone https://github.com/Microsoft/vcpkg.git
   cd vcpkg
   .\bootstrap-vcpkg.bat
   .\vcpkg integrate install
   ```

### Building ONNX Runtime

```cmd
# Clone ONNX Runtime
git clone --recursive https://github.com/Microsoft/onnxruntime.git
cd onnxruntime

# Configure build
.\build.bat --config RelWithDebInfo --build_shared_lib --parallel --use_cuda --cuda_version 11.8

# Build
.\build.bat --config RelWithDebInfo --build_shared_lib --parallel --use_cuda --cuda_version 11.8
```

### Building Python Wheels

```cmd
# Build Python wheel
.\build.bat --config RelWithDebInfo --build_shared_lib --parallel --use_cuda --cuda_version 11.8 --build_wheel

# Install built wheel
pip install build\Windows\RelWithDebInfo\dist\onnxruntime_gpu-*.whl
```

## 📚 Additional Resources

### Windows-Specific Documentation
- [Windows Development Environment](https://docs.microsoft.com/en-us/windows/dev-environment/)
- [Visual Studio Documentation](https://docs.microsoft.com/en-us/visualstudio/)
- [Windows Subsystem for Linux](https://docs.microsoft.com/en-us/windows/wsl/)

### Performance Tuning
- [Windows Performance Toolkit](https://docs.microsoft.com/en-us/windows-hardware/test/wpt/)
- [ONNX Runtime Performance](https://onnxruntime.ai/docs/performance/)
- [CUDA on Windows](https://docs.nvidia.com/cuda/cuda-installation-guide-microsoft-windows/)

### Community Support
- [Microsoft Developer Community](https://developercommunity.visualstudio.com/)
- [Stack Overflow](https://stackoverflow.com/questions/tagged/windows)
- [ONNX Runtime GitHub Issues](https://github.com/microsoft/onnxruntime/issues)

## 🔧 Registry Modifications

### Performance Optimizations

```cmd
# Run as Administrator
reg add "HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management" /v "LargeSystemCache" /t REG_DWORD /d 1 /f
reg add "HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management" /v "SystemCacheLimit" /t REG_DWORD /d 0xFFFFFFFF /f
```

### File System Optimizations

```cmd
# Enable long paths
reg add "HKLM\SYSTEM\CurrentControlSet\Control\FileSystem" /v "LongPathsEnabled" /t REG_DWORD /d 1 /f

# Optimize for performance
reg add "HKLM\SYSTEM\CurrentControlSet\Control\FileSystem" /v "NtfsDisableLastAccessUpdate" /t REG_DWORD /d 1 /f
```

## 🚨 Security Considerations

### Windows Defender Exclusions

```cmd
# Add project directory to Windows Defender exclusions
# Windows Security > Virus & threat protection > Manage settings > Add or remove exclusions
# Add: C:\gptossOnnx
```

### Firewall Configuration

```cmd
# Allow Python through Windows Firewall
netsh advfirewall firewall add rule name="Python ONNX Runtime" dir=in action=allow program="C:\gptossOnnx\venv\Scripts\python.exe"
```

---

**Note**: This guide assumes you have basic Windows knowledge. If you encounter issues, try the automated setup script first (`python setup.py`), which handles most Windows-specific complexities automatically. 