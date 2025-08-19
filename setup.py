#!/usr/bin/env python3
"""
Setup script for GPT-OSS-20B-ONNX project

This script helps with the initial setup of the project,
including dependency installation and directory creation.
"""

import os
import subprocess
import sys
from pathlib import Path


def run_command(command, description):
    """Run a shell command and handle errors."""
    print(f"Running: {description}")
    try:
        result = subprocess.run(command, shell=True, check=True, capture_output=True, text=True)
        print(f"✓ {description} completed successfully")
        return True
    except subprocess.CalledProcessError as e:
        print(f"✗ {description} failed:")
        print(f"  Error: {e}")
        if e.stdout:
            print(f"  Output: {e.stdout}")
        if e.stderr:
            print(f"  Error output: {e.stderr}")
        return False


def check_python_version():
    """Check if Python version is compatible."""
    print("Checking Python version...")
    
    version = sys.version_info
    if version.major >= 3 and version.minor >= 8:
        print(f"✓ Python {version.major}.{version.minor}.{version.micro} is compatible")
        return True
    else:
        print(f"✗ Python {version.major}.{version.minor}.{version.micro} is not compatible")
        print("  This project requires Python 3.8 or higher")
        return False


def create_directories():
    """Create necessary directories."""
    print("Creating project directories...")
    
    directories = [
        "models",
        "models/gpt-oss-20b-onnx",
        "logs",
        "outputs"
    ]
    
    for directory in directories:
        Path(directory).mkdir(parents=True, exist_ok=True)
        print(f"✓ Created directory: {directory}")


def install_dependencies():
    """Install Python dependencies."""
    print("Installing Python dependencies...")
    
    # Check if pip is available
    try:
        subprocess.run([sys.executable, "-m", "pip", "--version"], check=True, capture_output=True)
    except subprocess.CalledProcessError:
        print("✗ pip is not available. Please install pip first.")
        return False
    
    # Install requirements
    if os.path.exists("requirements.txt"):
        success = run_command(
            f"{sys.executable} -m pip install -r requirements.txt",
            "Installing dependencies from requirements.txt"
        )
        return success
    else:
        print("✗ requirements.txt not found")
        return False


def create_virtual_environment():
    """Create and activate a virtual environment."""
    print("Setting up virtual environment...")
    
    venv_path = "venv"
    
    if os.path.exists(venv_path):
        print(f"✓ Virtual environment already exists at {venv_path}")
        return True
    
    success = run_command(
        f"{sys.executable} -m venv {venv_path}",
        "Creating virtual environment"
    )
    
    if success:
        print("\nVirtual environment created successfully!")
        print("\nTo activate the virtual environment:")
        if os.name == 'nt':  # Windows
            print(f"  {venv_path}\\Scripts\\activate")
        else:  # Unix/Linux/macOS
            print(f"  source {venv_path}/bin/activate")
        
        print("\nAfter activation, install dependencies with:")
        print("  pip install -r requirements.txt")
    
    return success


def check_system_requirements():
    """Check system requirements."""
    print("Checking system requirements...")
    
    # Check available memory (approximate)
    try:
        import psutil
        memory_gb = psutil.virtual_memory().total / (1024**3)
        if memory_gb >= 16:
            print(f"✓ RAM: {memory_gb:.1f} GB (sufficient)")
        else:
            print(f"⚠ RAM: {memory_gb:.1f} GB (16GB+ recommended)")
    except ImportError:
        print("ℹ RAM: Unable to check (psutil not installed)")
    
    # Check available disk space
    try:
        disk_usage = os.statvfs('.')
        free_gb = (disk_usage.f_frsize * disk_usage.f_bavail) / (1024**3)
        if free_gb >= 40:
            print(f"✓ Disk space: {free_gb:.1f} GB (sufficient)")
        else:
            print(f"⚠ Disk space: {free_gb:.1f} GB (40GB+ recommended)")
    except OSError:
        print("ℹ Disk space: Unable to check")


def main():
    """Main setup function."""
    print("=" * 60)
    print("GPT-OSS-20B-ONNX Project Setup")
    print("=" * 60)
    
    # Check Python version
    if not check_python_version():
        print("\nSetup cannot continue. Please upgrade Python to version 3.8 or higher.")
        sys.exit(1)
    
    print()
    
    # Check system requirements
    check_system_requirements()
    
    print()
    
    # Create directories
    create_directories()
    
    print()
    
    # Ask user about virtual environment
    print("Virtual Environment Setup:")
    print("1. Create a new virtual environment (recommended)")
    print("2. Use system Python (not recommended)")
    
    while True:
        choice = input("\nEnter your choice (1 or 2): ").strip()
        if choice in ['1', '2']:
            break
        print("Please enter 1 or 2")
    
    if choice == '1':
        if not create_virtual_environment():
            print("\nFailed to create virtual environment. Setup cannot continue.")
            sys.exit(1)
    else:
        print("\nUsing system Python. Proceeding with dependency installation...")
    
    print()
    
    # Install dependencies
    if not install_dependencies():
        print("\nFailed to install dependencies. Setup cannot continue.")
        sys.exit(1)
    
    print()
    print("=" * 60)
    print("Setup completed successfully!")
    print("=" * 60)
    
    print("\nNext steps:")
    print("1. Download the GPT-OSS-20B-ONNX model and tokenizer")
    print("   (See README.md for detailed instructions)")
    print("2. Test your installation:")
    print("   python test_installation.py")
    print("3. Run the model:")
    print("   python gpt_oss_inference.py --interactive")
    
    print("\nFor detailed instructions, see README.md")
    print("=" * 60)


if __name__ == "__main__":
    main() 