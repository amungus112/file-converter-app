param(
    [string]$Configuration = "Release",
    [string]$RuntimeIdentifier = "win-x64"
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path -Path (Join-Path $PSScriptRoot "..")
$artifactsRoot = Join-Path $repoRoot "artifacts"
$publishRoot = Join-Path $artifactsRoot "publish-${RuntimeIdentifier}"
$zipPath = Join-Path $artifactsRoot "FileConverter.zip"
$ffmpegTarget = Join-Path $repoRoot "src/FileConverter/Assets/ffmpeg/win-x64/ffmpeg.exe"

if (-not (Test-Path $artifactsRoot)) {
    New-Item -ItemType Directory -Path $artifactsRoot | Out-Null
}

$ffmpegDownloadUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip"
$ffmpegCache = Join-Path $artifactsRoot "ffmpeg-release-essentials.zip"
$ffmpegExtractRoot = Join-Path $artifactsRoot "ffmpeg-cache"

if (-not (Test-Path $ffmpegCache)) {
    Write-Host "Downloading FFmpeg binaries..."
    Invoke-WebRequest -Uri $ffmpegDownloadUrl -OutFile $ffmpegCache
}

if (Test-Path $ffmpegExtractRoot) {
    Remove-Item $ffmpegExtractRoot -Recurse -Force
}

Expand-Archive -LiteralPath $ffmpegCache -DestinationPath $ffmpegExtractRoot -Force

$ffmpegBinary = Get-ChildItem -Path $ffmpegExtractRoot -Filter "ffmpeg.exe" -Recurse | Select-Object -First 1

if ($null -eq $ffmpegBinary) {
    throw "Could not locate ffmpeg.exe inside downloaded archive."
}

Copy-Item -Path $ffmpegBinary.FullName -Destination $ffmpegTarget -Force

try {
    if (Test-Path $publishRoot) {
        Remove-Item $publishRoot -Recurse -Force
    }

    dotnet publish "$(Join-Path $repoRoot 'src/FileConverter/FileConverter.csproj')" `
        -c $Configuration `
        -r $RuntimeIdentifier `
        --self-contained true `
        /p:PublishSingleFile=true `
        /p:IncludeNativeLibrariesForSelfExtract=true `
        /p:IncludeAllContentForSelfExtract=true `
        /p:PublishTrimmed=false `
        /p:EnableCompressionInSingleFile=true `
        -o $publishRoot

    if (Test-Path $zipPath) {
        Remove-Item $zipPath -Force
    }

    Compress-Archive -Path (Join-Path $publishRoot '*') -DestinationPath $zipPath -Force
    Write-Host "Portable build created at $zipPath"
}
finally {
    if (Test-Path $ffmpegTarget) {
        Remove-Item $ffmpegTarget -Force
    }
}
