param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$Version = "1.0.0",
    [switch]$SkipNsis
)

$ErrorActionPreference = 'Stop'

function Ensure-Directory {
    param(
        [Parameter(Mandatory = $true)][string]$Path
    )

    if (-not (Test-Path -LiteralPath $Path)) {
        New-Item -ItemType Directory -Path $Path | Out-Null
    }
}

function Get-Download {
    param(
        [Parameter(Mandatory = $true)][string]$Uri,
        [Parameter(Mandatory = $true)][string]$Destination
    )

    if (-not (Test-Path -LiteralPath $Destination)) {
        Write-Host "Downloading $Uri" -ForegroundColor Cyan
        Invoke-WebRequest -Uri $Uri -OutFile $Destination
    }
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionRoot = Split-Path -Parent $scriptDir
$artifactsDir = Join-Path $solutionRoot 'artifacts'
$publishDir = Join-Path $artifactsDir 'publish'
$installerOutputDir = Join-Path $artifactsDir 'installer'
$downloadsDir = Join-Path $artifactsDir 'downloads'
$runtimeDir = Join-Path $solutionRoot 'runtime'
$thirdPartyDir = Join-Path $solutionRoot 'third_party'

Ensure-Directory -Path $artifactsDir

if (Test-Path -LiteralPath $publishDir) { Remove-Item -Recurse -Force $publishDir }
if (Test-Path -LiteralPath $installerOutputDir) { Remove-Item -Recurse -Force $installerOutputDir }
Ensure-Directory -Path $publishDir
Ensure-Directory -Path $installerOutputDir
Ensure-Directory -Path $downloadsDir
Ensure-Directory -Path $runtimeDir
Ensure-Directory -Path $thirdPartyDir

Write-Host "Publishing .NET application as self-contained ($Runtime)..." -ForegroundColor Green

dotnet restore (Join-Path $solutionRoot 'FileConverter.sln')
dotnet publish (Join-Path $solutionRoot 'src/FileConverter/FileConverter.csproj') `
    -c $Configuration `
    -r $Runtime `
    --self-contained `
    /p:PublishSingleFile=true `
    /p:IncludeAllContentForSelfExtract=true `
    /p:PublishReadyToRun=true `
    -o $publishDir

Write-Host 'Staging FFmpeg binaries...' -ForegroundColor Green
$ffmpegZip = Join-Path $downloadsDir 'ffmpeg-release-essentials.zip'
Get-Download -Uri 'https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip' -Destination $ffmpegZip

$ffmpegExtractRoot = Join-Path $downloadsDir 'ffmpeg_extract'
if (Test-Path -LiteralPath $ffmpegExtractRoot) {
    Remove-Item -Recurse -Force $ffmpegExtractRoot
}
Expand-Archive -Path $ffmpegZip -DestinationPath $ffmpegExtractRoot -Force

$ffmpegCandidate = Get-ChildItem -Path $ffmpegExtractRoot -Directory | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $ffmpegCandidate) {
    throw 'FFmpeg archive extraction failed.'
}

$ffmpegRuntimeDir = Join-Path $thirdPartyDir "ffmpeg/$Runtime"
if (Test-Path -LiteralPath $ffmpegRuntimeDir) {
    Remove-Item -Recurse -Force $ffmpegRuntimeDir
}
Ensure-Directory -Path $ffmpegRuntimeDir
Copy-Item -Path (Join-Path $ffmpegCandidate.FullName '*') -Destination $ffmpegRuntimeDir -Recurse -Force

$publishFfmpegDir = Join-Path $publishDir 'ffmpeg'
Ensure-Directory -Path $publishFfmpegDir
Copy-Item -Path (Join-Path $ffmpegRuntimeDir '*') -Destination $publishFfmpegDir -Recurse -Force

Write-Host 'Fetching Microsoft Visual C++ Redistributable...' -ForegroundColor Green
$vcRedistPath = Join-Path $runtimeDir 'vc_redist.x64.exe'
Get-Download -Uri 'https://aka.ms/vs/17/release/vc_redist.x64.exe' -Destination $vcRedistPath
Copy-Item -Path $vcRedistPath -Destination (Join-Path $publishDir 'vc_redist.x64.exe') -Force

if ($SkipNsis) {
    Write-Host 'Skipping NSIS compilation as requested.' -ForegroundColor Yellow
    return
}

$makensis = Get-Command 'makensis.exe' -ErrorAction SilentlyContinue
if (-not $makensis) {
    throw 'NSIS (makensis.exe) not found on PATH. Install NSIS to build the installer or pass -SkipNsis.'
}

$defines = @(
    "/DPRODUCT_VERSION=$Version",
    "/DPUBLISH_DIR=$publishDir",
    "/DOUTPUT_DIR=$installerOutputDir",
    "/DINSTALLER_FILENAME=FileConverterSetup.exe"
)

Write-Host 'Running NSIS compiler...' -ForegroundColor Green
& $makensis.Definition $defines (Join-Path $scriptDir 'FileConverterInstaller.nsi') | Write-Host

Write-Host "Installer created at $(Join-Path $installerOutputDir 'FileConverterSetup.exe')" -ForegroundColor Green
