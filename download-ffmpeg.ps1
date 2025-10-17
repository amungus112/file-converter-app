# PowerShell script to download FFmpeg binaries for Windows
# This downloads the essentials build from gyan.dev

param(
    [string]$OutputPath = "src\FileConverter\libs\ffmpeg"
)

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "FFmpeg Download Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# URLs for FFmpeg essentials build
$ffmpegUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip"
$tempZip = Join-Path $env:TEMP "ffmpeg.zip"
$tempExtract = Join-Path $env:TEMP "ffmpeg-extract"

# Ensure output directory exists
$fullOutputPath = Join-Path $PSScriptRoot $OutputPath
if (-not (Test-Path $fullOutputPath)) {
    New-Item -ItemType Directory -Path $fullOutputPath -Force | Out-Null
}

Write-Host "Output directory: $fullOutputPath" -ForegroundColor White
Write-Host ""

# Download FFmpeg
Write-Host "Downloading FFmpeg essentials..." -ForegroundColor Yellow
Write-Host "URL: $ffmpegUrl" -ForegroundColor Gray
Write-Host "This may take a few minutes (file is ~80-100 MB)..." -ForegroundColor Gray
Write-Host ""

try {
    Invoke-WebRequest -Uri $ffmpegUrl -OutFile $tempZip -UseBasicParsing
    Write-Host "Download completed!" -ForegroundColor Green
    Write-Host ""
} catch {
    Write-Host "Error downloading FFmpeg: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please download manually from:" -ForegroundColor Yellow
    Write-Host "https://www.gyan.dev/ffmpeg/builds/" -ForegroundColor White
    exit 1
}

# Extract archive
Write-Host "Extracting archive..." -ForegroundColor Yellow

# Clean temp extract directory
if (Test-Path $tempExtract) {
    Remove-Item -Path $tempExtract -Recurse -Force
}
New-Item -ItemType Directory -Path $tempExtract -Force | Out-Null

try {
    Expand-Archive -Path $tempZip -DestinationPath $tempExtract -Force
    Write-Host "Extraction completed!" -ForegroundColor Green
    Write-Host ""
} catch {
    Write-Host "Error extracting archive: $_" -ForegroundColor Red
    exit 1
}

# Find the bin directory (it's nested in a versioned folder)
$binDir = Get-ChildItem -Path $tempExtract -Recurse -Directory -Filter "bin" | Select-Object -First 1

if (-not $binDir) {
    Write-Host "Error: Could not find bin directory in extracted files" -ForegroundColor Red
    exit 1
}

Write-Host "Copying FFmpeg binaries..." -ForegroundColor Yellow
Write-Host "Source: $($binDir.FullName)" -ForegroundColor Gray
Write-Host ""

# Copy executables and DLLs
$copiedFiles = 0
Get-ChildItem -Path $binDir.FullName -Filter "*.exe" | ForEach-Object {
    Copy-Item -Path $_.FullName -Destination $fullOutputPath -Force
    Write-Host "  Copied: $($_.Name)" -ForegroundColor Gray
    $copiedFiles++
}

Get-ChildItem -Path $binDir.FullName -Filter "*.dll" | ForEach-Object {
    Copy-Item -Path $_.FullName -Destination $fullOutputPath -Force
    Write-Host "  Copied: $($_.Name)" -ForegroundColor Gray
    $copiedFiles++
}

Write-Host ""
Write-Host "Copied $copiedFiles files" -ForegroundColor Green
Write-Host ""

# Cleanup
Write-Host "Cleaning up temporary files..." -ForegroundColor Yellow
Remove-Item -Path $tempZip -Force -ErrorAction SilentlyContinue
Remove-Item -Path $tempExtract -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "Cleanup completed!" -ForegroundColor Green
Write-Host ""

# Display results
Write-Host "========================================" -ForegroundColor Green
Write-Host "FFmpeg Download Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

$ffmpegExe = Join-Path $fullOutputPath "ffmpeg.exe"
$ffprobeExe = Join-Path $fullOutputPath "ffprobe.exe"

Write-Host "Installed files:" -ForegroundColor White
if (Test-Path $ffmpegExe) {
    $size = (Get-Item $ffmpegExe).Length / 1MB
    Write-Host "  ✓ ffmpeg.exe ($([math]::Round($size, 1)) MB)" -ForegroundColor Green
} else {
    Write-Host "  ✗ ffmpeg.exe (not found)" -ForegroundColor Red
}

if (Test-Path $ffprobeExe) {
    $size = (Get-Item $ffprobeExe).Length / 1MB
    Write-Host "  ✓ ffprobe.exe ($([math]::Round($size, 1)) MB)" -ForegroundColor Green
} else {
    Write-Host "  ✗ ffprobe.exe (not found)" -ForegroundColor Red
}

$dllCount = (Get-ChildItem -Path $fullOutputPath -Filter "*.dll" -ErrorAction SilentlyContinue).Count
Write-Host "  ✓ $dllCount DLL files" -ForegroundColor Green

Write-Host ""
Write-Host "FFmpeg binaries are ready for building!" -ForegroundColor Cyan
Write-Host "You can now run: .\build.ps1" -ForegroundColor Cyan
Write-Host ""

# Verify FFmpeg version
Write-Host "Verifying FFmpeg..." -ForegroundColor Yellow
if (Test-Path $ffmpegExe) {
    & $ffmpegExe -version 2>&1 | Select-Object -First 1
}

Write-Host ""
Write-Host "Done!" -ForegroundColor Green
