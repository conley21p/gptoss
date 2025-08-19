@echo off
REM Windows batch script to run GPT-OSS-20B-ONNX in interactive mode
REM Make sure you have activated your virtual environment first

echo Starting GPT-OSS-20B-ONNX Interactive Mode...
echo.

REM Check if Python is available
python --version >nul 2>&1
if errorlevel 1 (
    echo Error: Python is not installed or not in PATH
    echo Please install Python 3.8+ and try again
    pause
    exit /b 1
)

REM Check if the main script exists
if not exist "gpt_oss_inference.py" (
    echo Error: gpt_oss_inference.py not found
    echo Please make sure you're in the correct directory
    pause
    exit /b 1
)

REM Run the interactive mode
echo Running GPT-OSS inference in interactive mode...
echo.
python gpt_oss_inference.py --interactive

echo.
echo Script finished. Press any key to exit...
pause >nul 