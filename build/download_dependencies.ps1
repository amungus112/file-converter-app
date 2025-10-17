param(
    [string]$Destination = (Join-Path (Split-Path $PSScriptRoot -Parent) "third_party")
)

$ErrorActionPreference = "Stop"

function Write-Section($message) {
    Write-Host "`n=== $message ===`n" -ForegroundColor Cyan
}

if (-not (Test-Path -LiteralPath $Destination)) {
    New-Item -ItemType Directory -Path $Destination -Force | Out-Null
}

$destinationRoot = (Resolve-Path -Path $Destination).Path
$downloadsDir = Join-Path $destinationRoot "downloads"
New-Item -ItemType Directory -Path $downloadsDir -Force | Out-Null

# --- FFmpeg ---
$ffmpegVersion = "6.1.1"
$ffmpegArchive = "ffmpeg-$ffmpegVersion-essentials_build.zip"
$ffmpegUrl = "https://www.gyan.dev/ffmpeg/builds/packages/$ffmpegArchive"
$ffmpegZipPath = Join-Path $downloadsDir $ffmpegArchive

if (-not (Test-Path -Path $ffmpegZipPath)) {
    Write-Section "Downloading FFmpeg $ffmpegVersion"
    Invoke-WebRequest -Uri $ffmpegUrl -OutFile $ffmpegZipPath
} else {
    Write-Host "FFmpeg archive already present. Skipping download."
}

Add-Type -AssemblyName System.IO.Compression.FileSystem

$ffmpegExtractRoot = Join-Path $downloadsDir "ffmpeg_extracted"
if (Test-Path -LiteralPath $ffmpegExtractRoot) {
    Remove-Item -Path $ffmpegExtractRoot -Recurse -Force
}
[System.IO.Compression.ZipFile]::ExtractToDirectory($ffmpegZipPath, $ffmpegExtractRoot)

$ffmpegInnerDir = Get-ChildItem -Path $ffmpegExtractRoot -Directory | Select-Object -First 1
if (-not $ffmpegInnerDir) {
    throw "Unable to locate inner FFmpeg directory within extracted archive."
}

$ffmpegTarget = Join-Path $destinationRoot "ffmpeg\win-x64"
if (Test-Path -LiteralPath $ffmpegTarget) {
    Remove-Item -Path $ffmpegTarget -Recurse -Force
}
New-Item -ItemType Directory -Path $ffmpegTarget -Force | Out-Null
Copy-Item -Path (Join-Path $ffmpegInnerDir.FullName '*') -Destination $ffmpegTarget -Recurse -Force

Remove-Item -Path $ffmpegExtractRoot -Recurse -Force

# --- Visual C++ Redistributable ---
$vcDir = Join-Path $destinationRoot "vcredist"
New-Item -ItemType Directory -Path $vcDir -Force | Out-Null
$vcTarget = Join-Path $vcDir "VC_redist.x64.exe"

if (-not (Test-Path -Path $vcTarget)) {
    Write-Section "Downloading Visual C++ Redistributable"
    Invoke-WebRequest -Uri "https://aka.ms/vs/17/release/vc_redist.x64.exe" -OutFile $vcTarget
} else {
    Write-Host "Visual C++ redistributable already present. Skipping download."
}

Write-Host "\nDependency download complete." -ForegroundColor Green
