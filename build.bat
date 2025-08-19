@echo off
echo Building GPT-OSS-20B ONNX Runtime Project...
echo.

REM Check if .NET is installed
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo Error: .NET SDK is not installed or not in PATH
    echo Please install .NET 8.0 SDK or later
    pause
    exit /b 1
)

REM Navigate to project directory
cd GptOssOnnx

REM Restore packages
echo Restoring NuGet packages...
dotnet restore
if %errorlevel% neq 0 (
    echo Error: Failed to restore packages
    pause
    exit /b 1
)

REM Build the project
echo Building project...
dotnet build --configuration Release
if %errorlevel% neq 0 (
    echo Error: Build failed
    pause
    exit /b 1
)

echo.
echo Build completed successfully!
echo.
echo To run the application:
echo 1. Ensure you have downloaded the GPT-OSS-20B ONNX model
echo 2. Place it in the 'gpt-oss-20b-onnx' folder
echo 3. Run: dotnet run
echo.
pause 