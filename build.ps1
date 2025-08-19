# GPT-OSS-20B ONNX Runtime Project Build Script
# Run this script in PowerShell to build and run the project

Write-Host "Building GPT-OSS-20B ONNX Runtime Project..." -ForegroundColor Green
Write-Host ""

# Check if .NET is installed
try {
    $dotnetVersion = dotnet --version
    Write-Host ".NET SDK version: $dotnetVersion" -ForegroundColor Cyan
} catch {
    Write-Host "Error: .NET SDK is not installed or not in PATH" -ForegroundColor Red
    Write-Host "Please install .NET 8.0 SDK or later" -ForegroundColor Yellow
    Read-Host "Press Enter to continue"
    exit 1
}

# Navigate to project directory
Set-Location -Path "GptOssOnnx"

# Restore packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: Failed to restore packages" -ForegroundColor Red
    Read-Host "Press Enter to continue"
    exit 1
}

# Build the project
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build --configuration Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: Build failed" -ForegroundColor Red
    Read-Host "Press Enter to continue"
    exit 1
}

Write-Host ""
Write-Host "Build completed successfully!" -ForegroundColor Green
Write-Host ""

# Check if model directory exists
$modelDir = "../gpt-oss-20b-onnx"
if (-not (Test-Path $modelDir)) {
    Write-Host "Warning: Model directory '$modelDir' not found!" -ForegroundColor Yellow
    Write-Host "You need to download the GPT-OSS-20B ONNX model first." -ForegroundColor Yellow
    Write-Host ""
}

Write-Host "To run the application:" -ForegroundColor Cyan
Write-Host "1. Ensure you have downloaded the GPT-OSS-20B ONNX model" -ForegroundColor White
Write-Host "2. Place it in the 'gpt-oss-20b-onnx' folder" -ForegroundColor White
Write-Host "3. Run: dotnet run" -ForegroundColor White
Write-Host ""

# Ask if user wants to run the application
$runApp = Read-Host "Do you want to run the application now? (y/n)"
if ($runApp -eq "y" -or $runApp -eq "Y") {
    Write-Host "Starting application..." -ForegroundColor Green
    dotnet run
} else {
    Write-Host "You can run the application later with: dotnet run" -ForegroundColor Cyan
}

Read-Host "Press Enter to continue" 