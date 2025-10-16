#requires -Version 7.0
[CmdletBinding()]
param(
    [ValidateSet('Debug','Release')]
    [string]$Configuration = 'Release',
    [string]$Version,
    [string]$PublishRuntime = 'win-x64',
    [switch]$SkipAcquireFfmpeg
)

function New-StableGuid {
    param(
        [Parameter(Mandatory)]
        [string]$Seed
    )

    $hash = [System.Security.Cryptography.MD5]::Create().ComputeHash([System.Text.Encoding]::UTF8.GetBytes($Seed))
    return ([System.Guid]::new($hash)).ToString().ToUpper()
}

function ConvertTo-Identifier {
    param(
        [Parameter(Mandatory)]
        [string]$Prefix,
        [Parameter(Mandatory)]
        [string]$Value
    )

    $clean = -join ($Value.ToCharArray() | ForEach-Object {
        if ([char]::IsLetterOrDigit($_)) { $_ } else { '_' }
    })

    if ($clean.Length -gt 50) {
        $clean = $clean.Substring(0, 50)
    }

    return "${Prefix}_${clean}"
}

$componentIds = [System.Collections.Generic.HashSet[string]]::new()

function Get-UniqueIdentifier {
    param(
        [Parameter(Mandatory)]
        [string]$BaseId
    )

    $candidate = $BaseId
    $index = 1
    while ($componentIds.Contains($candidate)) {
        $candidate = "${BaseId}_${index}"
        $index++
    }

    $componentIds.Add($candidate) | Out-Null
    return $candidate
}

$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$publishDir = Join-Path $root "dist\publish\FileConverter.App"
$installerDir = Join-Path $root "dist\installer"

if (-not $SkipAcquireFfmpeg.IsPresent) {
    Write-Host 'Ensuring FFmpeg assets are available...' -ForegroundColor Cyan
    & (Join-Path $PSScriptRoot 'acquire-ffmpeg.ps1')
}

if (-not (Test-Path $publishDir)) {
    [void](New-Item -ItemType Directory -Path $publishDir -Force)
}
if (-not (Test-Path $installerDir)) {
    [void](New-Item -ItemType Directory -Path $installerDir -Force)
}

$publishArgs = @(
    'publish',
    (Join-Path $root 'src\FileConverter.App\FileConverter.App.csproj'),
    '-c', $Configuration,
    '-r', $PublishRuntime,
    '--self-contained',
    '/p:PublishSingleFile=true',
    '/p:IncludeNativeLibrariesForSelfExtract=true',
    '/p:IncludeAllContentForSelfExtract=false',
    '/p:PublishDir=' + $publishDir
)

if ($Version) {
    $publishArgs += "/p:Version=$Version"
}
elseif ($env:FILECONVERTER_VERSION) {
    $publishArgs += "/p:Version=$($env:FILECONVERTER_VERSION)"
}

Write-Host "dotnet $($publishArgs -join ' ')" -ForegroundColor DarkGray
& dotnet $publishArgs

if ($LASTEXITCODE -ne 0) {
    throw 'dotnet publish failed.'
}

Write-Host 'Publishing completed.' -ForegroundColor Green

$payloadFile = Join-Path $root 'packaging\FileConverter.App.Installer\GeneratedPayload.wxs'
$componentIds.Clear()
$builder = [System.Text.StringBuilder]::new()
$null = $builder.AppendLine('<?xml version="1.0" encoding="utf-8"?>')
$null = $builder.AppendLine('<Wix xmlns="http://wixtoolset.org/schemas/v4/wxs">')
$null = $builder.AppendLine('  <Fragment>')
$null = $builder.AppendLine('    <ComponentGroup Id="PublishPayloadGroup">')

$rootFiles = Get-ChildItem -Path $publishDir -File -ErrorAction SilentlyContinue
foreach ($file in $rootFiles) {
    if ($file.Name -ieq 'FileConverter.App.exe') {
        continue
    }

    $relativePath = [System.IO.Path]::GetRelativePath($publishDir, $file.FullName) -replace '/', '\\'
    $componentId = Get-UniqueIdentifier (ConvertTo-Identifier -Prefix 'File' -Value $relativePath)
    $seed = "FileConverter.App::$($relativePath.ToLowerInvariant())"
    $guid = New-StableGuid $seed
    $source = [System.Security.SecurityElement]::Escape("$(var.PublishDir)\$relativePath")

    $null = $builder.AppendLine("      <Component Id=\"$componentId\" Directory=\"INSTALLFOLDER\" Guid=\"$guid\">")
    $null = $builder.AppendLine("        <File Source=\"$source\" KeyPath=\"yes\" />")
    $null = $builder.AppendLine('      </Component>')
}

$ffmpegRoot = Join-Path $publishDir 'ffmpeg'
if (Test-Path $ffmpegRoot) {
    $ffmpegFiles = Get-ChildItem -Path $ffmpegRoot -File -ErrorAction SilentlyContinue
    foreach ($file in $ffmpegFiles) {
        $relativePath = [System.IO.Path]::GetRelativePath($publishDir, $file.FullName) -replace '/', '\\'
        $componentId = Get-UniqueIdentifier (ConvertTo-Identifier -Prefix 'Ffmpeg' -Value $relativePath)
        $seed = "FileConverter.App::$($relativePath.ToLowerInvariant())"
        $guid = New-StableGuid $seed
        $source = [System.Security.SecurityElement]::Escape("$(var.PublishDir)\$relativePath")

        $null = $builder.AppendLine("      <Component Id=\"$componentId\" Directory=\"FfmpegDirectory\" Guid=\"$guid\">")
        $null = $builder.AppendLine("        <File Source=\"$source\" KeyPath=\"yes\" />")
        $null = $builder.AppendLine('      </Component>')
    }
} else {
    Write-Warning "FFmpeg directory was not found at $ffmpegRoot."
}

$null = $builder.AppendLine('    </ComponentGroup>')
$null = $builder.AppendLine('  </Fragment>')
$null = $builder.AppendLine('</Wix>')

[System.IO.File]::WriteAllText($payloadFile, $builder.ToString(), [System.Text.Encoding]::UTF8)

$effectiveVersion = $Version
if (-not $effectiveVersion -and $env:FILECONVERTER_VERSION) {
    $effectiveVersion = $env:FILECONVERTER_VERSION
}
if (-not $effectiveVersion) {
    $effectiveVersion = Get-Content (Join-Path $root 'Directory.Build.props') -Raw |
        Select-String -Pattern '<VersionPrefix>([0-9\.]+)</VersionPrefix>' |
        ForEach-Object { $_.Matches[0].Groups[1].Value }
}

$msbuildProperties = @{
    FileConverterPublishDir = $publishDir
    ProductVersion = $effectiveVersion
}

if ($env:FILECONVERTER_CODESIGN_CERT_PATH) {
    $msbuildProperties['SigningCertificatePath'] = $env:FILECONVERTER_CODESIGN_CERT_PATH
}
if ($env:FILECONVERTER_CODESIGN_CERT_PASSWORD) {
    $msbuildProperties['SigningCertificatePassword'] = $env:FILECONVERTER_CODESIGN_CERT_PASSWORD
}
if ($env:FILECONVERTER_CODESIGN_TIMESTAMP_URL) {
    $msbuildProperties['SigningTimestampUrl'] = $env:FILECONVERTER_CODESIGN_TIMESTAMP_URL
}

$propertyArgs = @()
foreach ($key in $msbuildProperties.Keys) {
    $value = $msbuildProperties[$key]
    $propertyArgs += "/p:$key=`"$value`""
}

$wixArgs = @(
    'build',
    (Join-Path $root 'packaging\FileConverter.App.Installer\FileConverter.App.Installer.wixproj'),
    '-c', $Configuration
) + $propertyArgs

Write-Host "dotnet $($wixArgs -join ' ')" -ForegroundColor DarkGray
& dotnet $wixArgs
if ($LASTEXITCODE -ne 0) {
    throw 'WiX build failed.'
}

$msi = Get-ChildItem -Path (Join-Path $root 'packaging\FileConverter.App.Installer\bin' ) -Recurse -Filter '*.msi' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $msi) {
    throw 'Unable to locate MSI output from WiX build.'
}

$targetMsi = Join-Path $installerDir $msi.Name
Copy-Item -LiteralPath $msi.FullName -Destination $targetMsi -Force

if ($env:FILECONVERTER_CODESIGN_CERT_PATH) {
    $signtool = Get-Command 'signtool.exe' -ErrorAction SilentlyContinue
    if ($signtool) {
        Write-Host 'Code signing installer...' -ForegroundColor Cyan
        $signArgs = @('sign', '/f', $env:FILECONVERTER_CODESIGN_CERT_PATH)
        if ($env:FILECONVERTER_CODESIGN_CERT_PASSWORD) {
            $signArgs += @('/p', $env:FILECONVERTER_CODESIGN_CERT_PASSWORD)
        }
        $signArgs += @('/fd', 'SHA256', '/tr', ($env:FILECONVERTER_CODESIGN_TIMESTAMP_URL ?? 'http://timestamp.digicert.com'), '/td', 'SHA256', $targetMsi)
        & $signtool $signArgs
        if ($LASTEXITCODE -ne 0) {
            throw 'signtool.exe returned a non-zero exit code.'
        }
        Write-Host 'Signing complete.' -ForegroundColor Green
    } else {
        Write-Warning 'Code signing certificate variables were provided but signtool.exe was not found on PATH. Skipping signing.'
    }
} else {
    Write-Host 'No code signing certificate configured; leaving installer unsigned.' -ForegroundColor Yellow
}

Write-Host "Installer available at $targetMsi" -ForegroundColor Green
