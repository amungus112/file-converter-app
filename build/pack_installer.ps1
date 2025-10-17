param(
    [string]$Configuration = "Release",
    [string]$RuntimeIdentifier = "win-x64",
    [string]$Version = "1.0.0",
    [string]$OutputRoot = (Join-Path (Split-Path $PSScriptRoot -Parent) "artifacts")
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectFile = Join-Path $repoRoot "src\FileConverter.App\FileConverter.App.csproj"
$publishDir = Join-Path $OutputRoot "publish\$RuntimeIdentifier"

Write-Host "Building FileConverter $Version for $RuntimeIdentifier" -ForegroundColor Cyan

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw "dotnet SDK not found on PATH. Install .NET 8 SDK from https://dotnet.microsoft.com/download before continuing."
}

& "$PSScriptRoot\download_dependencies.ps1" -Destination (Join-Path $repoRoot "third_party")

if (-not (Test-Path -LiteralPath $OutputRoot)) {
    New-Item -ItemType Directory -Path $OutputRoot -Force | Out-Null
}

if (Test-Path -LiteralPath $publishDir) {
    Remove-Item -Path $publishDir -Recurse -Force
}
New-Item -ItemType Directory -Path $publishDir -Force | Out-Null

Write-Host "Publishing self-contained application..." -ForegroundColor Cyan

dotnet restore $projectFile

dotnet publish $projectFile `
    -c $Configuration `
    -r $RuntimeIdentifier `
    --self-contained true `
    /p:PublishSingleFile=true `
    /p:IncludeNativeLibrariesForSelfExtract=true `
    /p:PublishTrimmed=false `
    /p:PublishReadyToRun=false `
    /p:IncludeAllContentForSelfExtract=true `
    -o $publishDir

$ffmpegSource = Join-Path (Join-Path $repoRoot "third_party\ffmpeg") $RuntimeIdentifier
if (Test-Path -LiteralPath $ffmpegSource) {
    Write-Host "Copying FFmpeg binaries..." -ForegroundColor Cyan
    $ffmpegTarget = Join-Path $publishDir "ffmpeg"
    if (Test-Path -LiteralPath $ffmpegTarget) {
        Remove-Item -Path $ffmpegTarget -Recurse -Force
    }
    New-Item -ItemType Directory -Path $ffmpegTarget -Force | Out-Null
    Copy-Item -Path (Join-Path $ffmpegSource '*') -Destination $ffmpegTarget -Recurse -Force
} else {
    Write-Warning "FFmpeg binaries were not found at $ffmpegSource"
}

$vcSource = Join-Path $repoRoot "third_party\vcredist\VC_redist.x64.exe"
if (Test-Path -LiteralPath $vcSource) {
    Copy-Item -Path $vcSource -Destination (Join-Path $publishDir "VC_redist.x64.exe") -Force
} else {
    Write-Warning "Visual C++ redistributable executable was not found at $vcSource"
}

$iscc = Get-Command "iscc.exe" -ErrorAction SilentlyContinue
if (-not $iscc) {
    throw "Inno Setup Compiler (iscc.exe) was not found on PATH. Install Inno Setup 6+ and ensure iscc.exe is available."
}

$installerScript = Join-Path $repoRoot "installer\FileConverterSetup.iss"
if (-not (Test-Path -LiteralPath $installerScript)) {
    throw "Installer script not found at $installerScript"
}

Write-Host "Running Inno Setup compiler..." -ForegroundColor Cyan

$innoArgs = @(
    "/DAPP_VERSION=$Version",
    "/DPUBLISH_DIR=$publishDir",
    "/DOUTPUT_DIR=$OutputRoot"
)

& $iscc.Path $installerScript $innoArgs

Write-Host "\nInstaller build complete. Artifacts located in $OutputRoot" -ForegroundColor Green
