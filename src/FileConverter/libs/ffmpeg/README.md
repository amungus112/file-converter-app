# FFmpeg Binaries

This directory should contain the FFmpeg binaries for Windows.

## Download FFmpeg

1. Visit: https://www.gyan.dev/ffmpeg/builds/
2. Download: `ffmpeg-release-essentials.zip`
3. Extract the archive
4. Copy the following files to this directory:
   - `ffmpeg.exe`
   - `ffprobe.exe`
   - All `.dll` files from the `bin` folder

## Alternative: Automated Download (PowerShell)

Run this PowerShell script from the project root:

```powershell
$ffmpegDir = "src\FileConverter\libs\ffmpeg"
$url = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip"
$zipPath = "$env:TEMP\ffmpeg.zip"

Write-Host "Downloading FFmpeg..."
Invoke-WebRequest -Uri $url -OutFile $zipPath

Write-Host "Extracting..."
Expand-Archive -Path $zipPath -DestinationPath "$env:TEMP\ffmpeg" -Force

Write-Host "Copying binaries..."
Copy-Item "$env:TEMP\ffmpeg\ffmpeg-*\bin\*.exe" -Destination $ffmpegDir
Copy-Item "$env:TEMP\ffmpeg\ffmpeg-*\bin\*.dll" -Destination $ffmpegDir

Write-Host "Cleaning up..."
Remove-Item $zipPath -Force
Remove-Item "$env:TEMP\ffmpeg" -Recurse -Force

Write-Host "Done! FFmpeg binaries installed."
```

## Required Files

The following files are needed (approximate):
- `ffmpeg.exe` (~100 MB)
- `ffprobe.exe` (~100 MB)
- Supporting DLL files

## Note

FFmpeg is not included in the repository due to its large size (~200 MB).
You must download it separately before building the installer.

The build scripts will check for FFmpeg and warn if it's missing.

## License

FFmpeg is licensed under the LGPL v2.1 or later.
See: https://ffmpeg.org/legal.html
