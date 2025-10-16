param(
    [string]$Destination = (Join-Path $PSScriptRoot '..\Assets\ffmpeg'),
    [string]$DownloadUrl = 'https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip'
)

$ErrorActionPreference = 'Stop'

Write-Host "Downloading FFmpeg binaries from $DownloadUrl" -ForegroundColor Cyan
$tempZip = [System.IO.Path]::Combine([System.IO.Path]::GetTempPath(), "ffmpeg-$(New-Guid).zip")
Invoke-WebRequest -Uri $DownloadUrl -OutFile $tempZip

$extractPath = [System.IO.Path]::Combine([System.IO.Path]::GetTempPath(), "ffmpeg-$(New-Guid)")
[void](New-Item -ItemType Directory -Path $extractPath)

Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::ExtractToDirectory($tempZip, $extractPath)

$binFolder = Get-ChildItem -Path $extractPath -Directory -Filter 'ffmpeg*' | Select-Object -First 1
if (-not $binFolder) {
    throw "Unable to locate the extracted FFmpeg directory under $extractPath"
}

$binPath = Join-Path $binFolder.FullName 'bin'
if (-not (Test-Path $binPath)) {
    throw "Unable to locate the FFmpeg 'bin' directory under $binFolder"
}

Write-Host "Copying binaries into $Destination" -ForegroundColor Cyan
if (Test-Path $Destination) {
    Remove-Item -Path (Join-Path $Destination '*') -Recurse -Force -ErrorAction SilentlyContinue
} else {
    [void](New-Item -ItemType Directory -Path $Destination)
}

Get-ChildItem -Path $binPath -Filter '*.exe' | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $Destination -Force
}
Get-ChildItem -Path $binPath -Filter '*.dll' | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $Destination -Force
}

$licenseFiles = Get-ChildItem -Path $binFolder.FullName -Recurse -Filter 'LICENSE*' -File
foreach ($file in $licenseFiles) {
    Copy-Item -LiteralPath $file.FullName -Destination $Destination -Force
}

Remove-Item -LiteralPath $tempZip -Force
Remove-Item -LiteralPath $extractPath -Recurse -Force

Write-Host 'FFmpeg assets refreshed.' -ForegroundColor Green
