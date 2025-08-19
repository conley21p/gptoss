#!/bin/bash

# Unix/Linux/macOS shell script to run GPT-OSS-20B-ONNX in interactive mode
# Make sure you have activated your virtual environment first

echo "Starting GPT-OSS-20B-ONNX Interactive Mode..."
echo

# Check if Python is available
if ! command -v python3 &> /dev/null; then
    if ! command -v python &> /dev/null; then
        echo "Error: Python is not installed or not in PATH"
        echo "Please install Python 3.8+ and try again"
        exit 1
    else
        PYTHON_CMD="python"
    fi
else
    PYTHON_CMD="python3"
fi

# Check if the main script exists
if [ ! -f "gpt_oss_inference.py" ]; then
    echo "Error: gpt_oss_inference.py not found"
    echo "Please make sure you're in the correct directory"
    exit 1
fi

# Run the interactive mode
echo "Running GPT-OSS inference in interactive mode..."
echo
$PYTHON_CMD gpt_oss_inference.py --interactive

echo
echo "Script finished." 