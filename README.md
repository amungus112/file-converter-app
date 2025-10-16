# FileConverter.App

This repository contains a minimal .NET 8 application and the tooling required to generate an offline Windows installer that bundles FFmpeg binaries. The installer is produced with the WiX Toolset and is designed to be built from Windows or Linux build agents that have .NET 8 SDK and the WiX Toolset SDK (v4) installed.

## Repository layout

```
├── Assets
│   └── ffmpeg              # FFmpeg binaries (downloaded via script)
├── docs
│   └── windows-installer.md
├── packaging
│   └── FileConverter.App.Installer   # WiX project
├── scripts
│   ├── acquire-ffmpeg.ps1   # Downloads FFmpeg release binaries
│   └── build-windows-installer.ps1   # Orchestrates publish + packaging
└── src
    └── FileConverter.App    # Minimal .NET executable entry point
```

## Getting started

1. Restore FFmpeg binaries using the helper script (PowerShell):
   ```powershell
   ./scripts/acquire-ffmpeg.ps1
   ```

2. Build the self-contained Windows x64 publish folder and create an MSI installer:
   ```powershell
   ./scripts/build-windows-installer.ps1 -Configuration Release -Version 1.2.0
   ```

   Environment variables `FILECONVERTER_VERSION`, `FILECONVERTER_CODESIGN_CERT_PATH`, `FILECONVERTER_CODESIGN_CERT_PASSWORD`, and `FILECONVERTER_CODESIGN_TIMESTAMP_URL` can also be used to control versioning and optional code-signing behaviour.

   The script writes all publish outputs to `dist/publish/FileConverter.App` and the resulting installer to `dist/installer`.

Detailed instructions and troubleshooting tips are available in [`docs/windows-installer.md`](docs/windows-installer.md).
