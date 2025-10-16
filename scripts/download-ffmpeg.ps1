[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$Destination,
    [string]$Version = "6.1.1",
    [ValidateSet("essentials_build", "full_build")][string]$Flavor = "full_build",
    [ValidateSet("win64", "win32")][string]$Architecture = "win64",
    [string]$BaseUri = "https://www.gyan.dev/ffmpeg/builds",
    [string]$ExpectedSha256
)

Begin {
    $ErrorActionPreference = "Stop"
}

Process {
    if (-not (Test-Path -LiteralPath $Destination)) {
        New-Item -ItemType Directory -Path $Destination | Out-Null
    }

    $packageName = "ffmpeg-$Version-$Flavor.zip"
    $downloadUri = "$BaseUri/packages/$packageName"
    $packagePath = Join-Path $Destination $packageName

    Write-Verbose "Downloading FFmpeg from $downloadUri"
    if (-not (Test-Path -LiteralPath $packagePath)) {
        Invoke-WebRequest -Uri $downloadUri -OutFile $packagePath
    } else {
        Write-Verbose "Archive already exists at $packagePath. Skipping download."
    }

    if ($ExpectedSha256) {
        $hash = (Get-FileHash -Algorithm SHA256 -Path $packagePath).Hash.ToLowerInvariant()
        if ($hash -ne $ExpectedSha256.ToLowerInvariant()) {
            Throw "SHA256 hash mismatch for $packagePath. Expected $ExpectedSha256 but found $hash."
        }
    }

    $extractRoot = Join-Path $Destination "extracted"
    if (Test-Path -LiteralPath $extractRoot) {
        Remove-Item -Path $extractRoot -Recurse -Force
    }

    Expand-Archive -Path $packagePath -DestinationPath $extractRoot -Force

    $ffmpegFolder = Get-ChildItem -Path $extractRoot -Directory |
        Where-Object { $_.Name -like "ffmpeg*" } |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    if (-not $ffmpegFolder) {
        Throw "Unable to locate FFmpeg directory in $extractRoot."
    }

    $ffmpegFolder.FullName
}
