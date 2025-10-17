# Build script for FileConverter Installer
# This script publishes the .NET application as self-contained and creates the installer

param(
    [string]$Configuration = "Release",
    [string]$InnoSetupPath = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
)

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "FileConverter Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Get script directory
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = $scriptDir
$srcDir = Join-Path $projectRoot "src\FileConverter"
$publishDir = Join-Path $projectRoot "publish"
$installerDir = Join-Path $projectRoot "installer"
$outputDir = Join-Path $projectRoot "output"

# Clean previous builds
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
if (Test-Path $publishDir) {
    Remove-Item -Path $publishDir -Recurse -Force
}
if (Test-Path $outputDir) {
    Remove-Item -Path $outputDir -Recurse -Force
}

New-Item -ItemType Directory -Path $publishDir -Force | Out-Null
New-Item -ItemType Directory -Path $outputDir -Force | Out-Null

Write-Host "Clean completed." -ForegroundColor Green
Write-Host ""

# Restore NuGet packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
Push-Location $srcDir
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Pop-Location
    throw "NuGet restore failed"
}
Pop-Location
Write-Host "Restore completed." -ForegroundColor Green
Write-Host ""

# Publish self-contained .NET application
Write-Host "Publishing self-contained .NET 8 application..." -ForegroundColor Yellow
Write-Host "  Configuration: $Configuration" -ForegroundColor Gray
Write-Host "  Runtime: win-x64 (self-contained)" -ForegroundColor Gray
Write-Host "  Output: $publishDir" -ForegroundColor Gray
Write-Host ""

Push-Location $srcDir
dotnet publish `
    --configuration $Configuration `
    --runtime win-x64 `
    --self-contained true `
    --output $publishDir `
    -p:PublishSingleFile=false `
    -p:PublishTrimmed=false `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true

if ($LASTEXITCODE -ne 0) {
    Pop-Location
    throw "dotnet publish failed"
}
Pop-Location

Write-Host "Publish completed successfully!" -ForegroundColor Green
Write-Host ""

# Download FFmpeg binaries
Write-Host "Setting up FFmpeg binaries..." -ForegroundColor Yellow
$ffmpegDir = Join-Path $publishDir "libs\ffmpeg"
New-Item -ItemType Directory -Path $ffmpegDir -Force | Out-Null

Write-Host "  Note: FFmpeg binaries should be manually downloaded from https://ffmpeg.org/download.html" -ForegroundColor Gray
Write-Host "  and placed in: $ffmpegDir" -ForegroundColor Gray
Write-Host ""

# Display publish output info
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Published Files Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
$publishedFiles = Get-ChildItem -Path $publishDir -Recurse -File
$totalSize = ($publishedFiles | Measure-Object -Property Length -Sum).Sum / 1MB
Write-Host "Total files: $($publishedFiles.Count)" -ForegroundColor White
Write-Host "Total size: $([math]::Round($totalSize, 2)) MB" -ForegroundColor White
Write-Host "Location: $publishDir" -ForegroundColor White
Write-Host ""

# Check for Inno Setup
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Creating Installer with Inno Setup" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

if (Test-Path $InnoSetupPath) {
    Write-Host "Inno Setup found at: $InnoSetupPath" -ForegroundColor Green
    Write-Host "Compiling installer..." -ForegroundColor Yellow
    Write-Host ""
    
    $issFile = Join-Path $installerDir "FileConverterSetup.iss"
    
    & $InnoSetupPath $issFile
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-Host "========================================" -ForegroundColor Green
        Write-Host "BUILD SUCCESSFUL!" -ForegroundColor Green
        Write-Host "========================================" -ForegroundColor Green
        Write-Host ""
        
        $setupFile = Join-Path $outputDir "FileConverterSetup.exe"
        if (Test-Path $setupFile) {
            $setupSize = (Get-Item $setupFile).Length / 1MB
            Write-Host "Installer created successfully!" -ForegroundColor Green
            Write-Host "  Location: $setupFile" -ForegroundColor White
            Write-Host "  Size: $([math]::Round($setupSize, 2)) MB" -ForegroundColor White
            Write-Host ""
            Write-Host "You can now distribute FileConverterSetup.exe" -ForegroundColor Cyan
            Write-Host "Double-click to launch the GUI installer wizard!" -ForegroundColor Cyan
        }
    } else {
        Write-Host "Inno Setup compilation failed!" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "Inno Setup not found at: $InnoSetupPath" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please install Inno Setup 6 from: https://jrsoftware.org/isinfo.php" -ForegroundColor Yellow
    Write-Host "Or specify the correct path using -InnoSetupPath parameter" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Published files are ready in: $publishDir" -ForegroundColor Cyan
    Write-Host "You can manually compile the installer using:" -ForegroundColor Cyan
    Write-Host "  $issFile" -ForegroundColor White
}

Write-Host ""
Write-Host "Build process completed." -ForegroundColor Cyan
