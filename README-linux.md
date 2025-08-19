# Linux Installation Guide for GPT-OSS-20B-ONNX

This guide provides detailed installation instructions for running GPT-OSS-20B-ONNX on Linux systems, including Windows Subsystem for Linux (WSL).

## 🐧 Supported Linux Distributions

- **Ubuntu** 20.04 LTS and later
- **Debian** 11 and later
- **CentOS** 8 and later
- **RHEL** 8 and later
- **Fedora** 33 and later
- **WSL** (Windows Subsystem for Linux) - Ubuntu, Debian, or CentOS
- **Other distributions** with Python 3.8+ support

## 📋 System Requirements

### Minimum Requirements
- **RAM**: 16GB (32GB+ recommended)
- **Storage**: 40GB free space
- **CPU**: x86_64 architecture with AVX2 support
- **Python**: 3.8 or higher

### Recommended Requirements
- **RAM**: 32GB or more
- **Storage**: 100GB+ free space (SSD recommended)
- **CPU**: Intel i7/Ryzen 7 or better
- **GPU**: NVIDIA GPU with CUDA support (optional but recommended)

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

#### Step 1: System Package Updates

**Ubuntu/Debian**:
```bash
sudo apt update && sudo apt upgrade -y
sudo apt install -y build-essential python3-dev python3-pip python3-venv
sudo apt install -y git curl wget
```

**CentOS/RHEL/Fedora**:
```bash
# CentOS/RHEL 8+
sudo dnf update -y
sudo dnf groupinstall -y "Development Tools"
sudo dnf install -y python3-devel python3-pip python3-venv
sudo dnf install -y git curl wget

# Fedora
sudo dnf update -y
sudo dnf groupinstall -y "Development Tools"
sudo dnf install -y python3-devel python3-pip python3-venv
sudo dnf install -y git curl wget
```

**Arch Linux**:
```bash
sudo pacman -Syu
sudo pacman -S base-devel python python-pip python-virtualenv
sudo pacman -S git curl wget
```

#### Step 2: Python Environment Setup

1. **Check Python version**:
   ```bash
   python3 --version
   # Should be 3.8 or higher
   ```

2. **Create virtual environment**:
   ```bash
   python3 -m venv venv
   source venv/bin/activate
   ```

3. **Upgrade pip**:
   ```bash
   pip install --upgrade pip setuptools wheel
   ```

#### Step 3: Install Dependencies

1. **Install system dependencies for ONNX Runtime**:
   ```bash
   # Ubuntu/Debian
   sudo apt install -y libgomp1 libblas3 liblapack3 libatlas-base-dev
   
   # CentOS/RHEL/Fedora
   sudo dnf install -y openblas-devel lapack-devel atlas-devel
   ```

2. **Install Python packages**:
   ```bash
   pip install -r requirements.txt
   ```

## 🐧 WSL (Windows Subsystem for Linux) Setup

### Prerequisites

1. **Enable WSL** on Windows:
   ```powershell
   # Run as Administrator in PowerShell
   dism.exe /online /enable-feature /featurename:Microsoft-Windows-Subsystem-Linux /all /norestart
   dism.exe /online /enable-feature /featurename:VirtualMachinePlatform /all /norestart
   ```

2. **Restart Windows**

3. **Install WSL 2**:
   ```powershell
   wsl --install
   ```

4. **Install Ubuntu from Microsoft Store** or use:
   ```powershell
   wsl --install -d Ubuntu
   ```

### WSL-Specific Installation

1. **Update WSL**:
   ```bash
   sudo apt update && sudo apt upgrade -y
   ```

2. **Install required packages**:
   ```bash
   sudo apt install -y build-essential python3-dev python3-pip python3-venv
   sudo apt install -y git curl wget
   sudo apt install -y libgomp1 libblas3 liblapack3
   ```

3. **Follow the standard Linux installation steps** above

### WSL Performance Optimization

1. **Create `.wslconfig`** in your Windows user directory:
   ```ini
   [wsl2]
   memory=16GB
   processors=8
   swap=4GB
   localhostForwarding=true
   ```

2. **Restart WSL**:
   ```powershell
   wsl --shutdown
   wsl
   ```

## 🔧 GPU Support (Optional)

### NVIDIA GPU with CUDA

1. **Install NVIDIA drivers**:
   ```bash
   # Ubuntu/Debian
   sudo apt install -y nvidia-driver-470
   
   # CentOS/RHEL/Fedora
   sudo dnf install -y nvidia-driver
   ```

2. **Install CUDA Toolkit**:
   ```bash
   # Download from NVIDIA website or use package manager
   wget https://developer.download.nvidia.com/compute/cuda/repos/ubuntu2004/x86_64/cuda-ubuntu2004.pin
   sudo mv cuda-ubuntu2004.pin /etc/apt/preferences.d/cuda-repository-pin-600
   sudo apt-key adv --fetch-keys https://developer.download.nvidia.com/compute/cuda/repos/ubuntu2004/x86_64/7fa2af80.pub
   sudo add-apt-repository "deb https://developer.download.nvidia.com/compute/cuda/repos/ubuntu2004/x86_64/ /"
   sudo apt update
   sudo apt install -y cuda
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

### AMD GPU with ROCm

1. **Install ROCm**:
   ```bash
   # Ubuntu 20.04+
   sudo apt update
   sudo apt install -y wget gnupg2
   wget -q -O - https://repo.radeon.com/rocm/rocm.gpg.key | sudo apt-key add -
   echo 'deb [arch=amd64] https://repo.radeon.com/rocm/apt/debian ubuntu main' | sudo tee /etc/apt/sources.list.d/rocm.list
   sudo apt update
   sudo apt install -y rocm-hip-sdk
   ```

2. **Install ROCm-enabled ONNX Runtime**:
   ```bash
   pip install onnxruntime-rocm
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
python3 gpt_oss_inference.py --prompt "Write a haiku about Linux"

# Custom parameters
python3 gpt_oss_inference.py \
    --prompt "Explain open source software" \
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
free -h

# Reduce max_length parameter
python3 gpt_oss_inference.py --prompt "Your prompt" --max-length 50
```

#### 4. **ONNX Runtime errors**
```bash
# Check ONNX Runtime installation
python3 -c "import onnxruntime; print(onnxruntime.__version__)"

# Reinstall ONNX Runtime
pip uninstall onnxruntime onnxruntime-gpu
pip install onnxruntime
```

#### 5. **CUDA/GPU issues**
```bash
# Check NVIDIA driver
nvidia-smi

# Check CUDA installation
nvcc --version

# Check GPU availability in ONNX Runtime
python3 -c "
import onnxruntime as ort
print('Available providers:', ort.get_available_providers())
"
```

### Performance Issues

#### 1. **Slow inference**
```bash
# Check CPU usage
htop

# Check if GPU is being used
nvidia-smi

# Optimize ONNX Runtime settings in the script
```

#### 2. **High memory usage**
```bash
# Monitor memory usage
watch -n 1 free -h

# Reduce batch size and max_length parameters
```

### WSL-Specific Issues

#### 1. **WSL 2 performance issues**
```bash
# Check WSL version
wsl --list --verbose

# Update to WSL 2 if using WSL 1
wsl --set-version Ubuntu 2
```

#### 2. **File system performance**
```bash
# Access files from WSL file system, not Windows mounted drives
# Keep project files in /home/username/ not /mnt/c/
```

## 🔧 Advanced Configuration

### Environment Variables

```bash
# Add to ~/.bashrc or ~/.zshrc
export ONNXRUNTIME_PROVIDER_CUDA=1
export CUDA_VISIBLE_DEVICES=0
export OMP_NUM_THREADS=8
```

### ONNX Runtime Optimization

```bash
# Install additional optimization packages
pip install onnx onnxoptimizer

# Enable graph optimization in the script
session_options.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_ALL
```

### System Tuning

```bash
# Increase file descriptor limits
echo "* soft nofile 65536" | sudo tee -a /etc/security/limits.conf
echo "* hard nofile 65536" | sudo tee -a /etc/security/limits.conf

# Optimize swap usage
echo 'vm.swappiness=10' | sudo tee -a /etc/sysctl.conf
sudo sysctl -p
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

```bash
# Monitor system resources
htop
iotop
nvidia-smi -l 1  # GPU monitoring
```

### Logging

```bash
# Enable debug logging
export ONNXRUNTIME_LOG_LEVEL=1

# Check ONNX Runtime logs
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

## 📚 Additional Resources

### Linux-Specific Documentation
- [Ubuntu Installation Guide](https://ubuntu.com/tutorials/install-ubuntu-server)
- [CentOS Installation Guide](https://docs.centos.org/en-us/docs/)
- [WSL Documentation](https://docs.microsoft.com/en-us/windows/wsl/)

### Performance Tuning
- [Linux Performance](https://brendangregg.com/linuxperf.html)
- [ONNX Runtime Performance](https://onnxruntime.ai/docs/performance/)
- [CUDA Optimization](https://docs.nvidia.com/cuda/)

### Community Support
- [Ubuntu Forums](https://ubuntuforums.org/)
- [Stack Overflow](https://stackoverflow.com/questions/tagged/linux)
- [WSL GitHub Issues](https://github.com/microsoft/WSL/issues)

---

**Note**: This guide assumes you have basic Linux command-line knowledge. If you're new to Linux, consider starting with the automated setup script (`python3 setup.py`) which handles most of the complexity for you. 