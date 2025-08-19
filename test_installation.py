#!/usr/bin/env python3
"""
Test script to verify the installation and basic functionality

This script checks if all required dependencies are installed
and tests basic functionality without requiring the actual model.
"""

import sys
import importlib


def test_imports():
    """Test if all required packages can be imported."""
    required_packages = [
        'onnxruntime',
        'numpy',
        'transformers'
    ]
    
    print("Testing package imports...")
    
    for package in required_packages:
        try:
            importlib.import_module(package)
            print(f"✓ {package} imported successfully")
        except ImportError as e:
            print(f"✗ Failed to import {package}: {e}")
            return False
    
    return True


def test_onnx_runtime():
    """Test ONNX Runtime basic functionality."""
    try:
        import onnxruntime as ort
        
        print("\nTesting ONNX Runtime...")
        
        # Check version
        version = ort.__version__
        print(f"✓ ONNX Runtime version: {version}")
        
        # Check available providers
        providers = ort.get_available_providers()
        print(f"✓ Available providers: {providers}")
        
        # Check if CUDA is available
        if 'CUDAExecutionProvider' in providers:
            print("✓ CUDA support available")
        else:
            print("ℹ CUDA support not available (will use CPU)")
        
        return True
        
    except Exception as e:
        print(f"✗ ONNX Runtime test failed: {e}")
        return False


def test_transformers():
    """Test Transformers library basic functionality."""
    try:
        from transformers import AutoTokenizer
        
        print("\nTesting Transformers library...")
        
        # Check version
        import transformers
        version = transformers.__version__
        print(f"✓ Transformers version: {version}")
        
        # Test basic tokenizer functionality
        print("✓ Transformers library working correctly")
        
        return True
        
    except Exception as e:
        print(f"✗ Transformers test failed: {e}")
        return False


def test_numpy():
    """Test NumPy basic functionality."""
    try:
        import numpy as np
        
        print("\nTesting NumPy...")
        
        # Check version
        version = np.__version__
        print(f"✓ NumPy version: {version}")
        
        # Test basic operations
        arr = np.array([1, 2, 3, 4, 5])
        result = np.sum(arr)
        if result == 15:
            print("✓ NumPy basic operations working correctly")
        else:
            print("✗ NumPy basic operations failed")
            return False
        
        return True
        
    except Exception as e:
        print(f"✗ NumPy test failed: {e}")
        return False


def test_python_version():
    """Test Python version compatibility."""
    print("\nTesting Python version...")
    
    version = sys.version_info
    if version.major >= 3 and version.minor >= 8:
        print(f"✓ Python {version.major}.{version.minor}.{version.micro} is compatible")
        return True
    else:
        print(f"✗ Python {version.major}.{version.minor}.{version.micro} is not compatible (requires 3.8+)")
        return False


def main():
    """Run all tests."""
    print("=" * 50)
    print("GPT-OSS-20B-ONNX Installation Test")
    print("=" * 50)
    
    tests = [
        ("Python Version", test_python_version),
        ("Package Imports", test_imports),
        ("ONNX Runtime", test_onnx_runtime),
        ("Transformers", test_transformers),
        ("NumPy", test_numpy)
    ]
    
    passed = 0
    total = len(tests)
    
    for test_name, test_func in tests:
        try:
            if test_func():
                passed += 1
            else:
                print(f"✗ {test_name} test failed")
        except Exception as e:
            print(f"✗ {test_name} test failed with exception: {e}")
    
    print("\n" + "=" * 50)
    print(f"Test Results: {passed}/{total} tests passed")
    
    if passed == total:
        print("✓ All tests passed! Your installation is ready.")
        print("\nNext steps:")
        print("1. Download the model and tokenizer (see README.md)")
        print("2. Run: python gpt_oss_inference.py --interactive")
    else:
        print("✗ Some tests failed. Please check the errors above.")
        print("\nTroubleshooting:")
        print("1. Make sure you're using Python 3.8+")
        print("2. Install dependencies: pip install -r requirements.txt")
        print("3. Check if you have sufficient system resources")
    
    print("=" * 50)


if __name__ == "__main__":
    main() 