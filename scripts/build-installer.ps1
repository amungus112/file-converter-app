[CmdletBinding()] 
param(
    [string]$Configuration = "Release",
    [string]$RuntimeIdentifier = "win-x64",
    [string]$InnoSetupCompilerPath = "C:\\Program Files (x86)\\Inno Setup 6\\ISCC.exe",
    [string]$FfmpegVersion = "6.1.1",
    [ValidateSet("essentials_build", "full_build")][string]$FfmpegFlavor = "full_build",
    [string]$FfmpegSha256,
    [switch]$SkipInstaller
)

$ErrorActionPreference = 'Stop'

$root = (Resolve-Path -Path (Join-Path $PSScriptRoot "..")).ProviderPath
$projectFile = Join-Path $root "src/FileConverter.App/FileConverter.App.csproj"
$publishDir = Join-Path $root "publish"
$distDir = Join-Path $root "dist"
$cacheDir = Join-Path $root "cache"
$ffmpegCacheDir = Join-Path $cacheDir "ffmpeg"
$installerScript = Join-Path $root "installer/FileConverterSetup.iss"

Write-Host "Building FileConverter publish output..." -ForegroundColor Cyan
if (Test-Path -LiteralPath $publishDir) {
    Remove-Item -Path $publishDir -Recurse -Force
}
New-Item -ItemType Directory -Path $publishDir | Out-Null

if (-not (Test-Path -LiteralPath $distDir)) {
    New-Item -ItemType Directory -Path $distDir | Out-Null
}
if (-not (Test-Path -LiteralPath $cacheDir)) {
    New-Item -ItemType Directory -Path $cacheDir | Out-Null
}

& dotnet restore $projectFile

& dotnet publish $projectFile `
    -c $Configuration `
    -r $RuntimeIdentifier `
    --self-contained `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:PublishTrimmed=false `
    -o $publishDir

Write-Host "Downloading FFmpeg binaries..." -ForegroundColor Cyan
$ffmpegArgs = @{
    Destination = $ffmpegCacheDir
    Version     = $FfmpegVersion
    Flavor      = $FfmpegFlavor
}
if ($FfmpegSha256) {
    $ffmpegArgs.ExpectedSha256 = $FfmpegSha256
}
$ffmpegExtractionPath = & (Join-Path $PSScriptRoot "download-ffmpeg.ps1") @ffmpegArgs

$binSource = Join-Path $ffmpegExtractionPath "bin"
if (-not (Test-Path -LiteralPath $binSource)) {
    throw "Expected FFmpeg bin directory was not found at $binSource"
}

$publishFfmpegDir = Join-Path $publishDir "ffmpeg"
if (Test-Path -LiteralPath $publishFfmpegDir) {
    Remove-Item -Path $publishFfmpegDir -Recurse -Force
}
New-Item -ItemType Directory -Path $publishFfmpegDir | Out-Null

Copy-Item -Path (Join-Path $binSource '*') -Destination $publishFfmpegDir -Recurse -Force

$licenseSource = Join-Path $ffmpegExtractionPath "LICENSE.txt"
if (Test-Path -LiteralPath $licenseSource) {
    Copy-Item -Path $licenseSource -Destination (Join-Path $publishFfmpegDir "FFMPEG-LICENSE.txt") -Force
}

$presetsSource = Join-Path $ffmpegExtractionPath "presets"
if (Test-Path -LiteralPath $presetsSource) {
    Copy-Item -Path $presetsSource -Destination (Join-Path $publishFfmpegDir "presets") -Recurse -Force
}

try {
    Remove-Item -Path $ffmpegExtractionPath -Recurse -Force -ErrorAction Stop
} catch {
    Write-Warning "Unable to delete temporary FFmpeg extraction folder $ffmpegExtractionPath: $($_.Exception.Message)"
}

$assemblyPath = Join-Path $publishDir "FileConverter.App.exe"
if (-not (Test-Path -LiteralPath $assemblyPath)) {
    throw "Published application executable was not found at $assemblyPath"
}

$versionInfo = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($assemblyPath)
$appVersion = $versionInfo.ProductVersion
if ([string]::IsNullOrWhiteSpace($appVersion)) {
    $appVersion = "1.0.0"
}
$appVersion = $appVersion.Split('+')[0]

Write-Host "Detected application version $appVersion" -ForegroundColor Green

if ($SkipInstaller) {
    Write-Warning "SkipInstaller flag set. The published binaries are ready at $publishDir"
    return
}

if (-not (Test-Path -LiteralPath $InnoSetupCompilerPath)) {
    throw "Inno Setup compiler was not found at '$InnoSetupCompilerPath'. Install Inno Setup 6 or provide a custom path via -InnoSetupCompilerPath."
}

Write-Host "Compiling installer with Inno Setup..." -ForegroundColor Cyan
$arguments = @(
    "/DMyAppVersion=$appVersion",
    "/O$distDir",
    $installerScript
)

$process = Start-Process -FilePath $InnoSetupCompilerPath -ArgumentList $arguments -Wait -PassThru
if ($process.ExitCode -ne 0) {
    throw "Inno Setup compilation failed with exit code $($process.ExitCode)"
}

Write-Host "Installer built successfully. Output directory: $distDir" -ForegroundColor Green
