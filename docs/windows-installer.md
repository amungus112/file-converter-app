# Windows installer packaging guide

This document explains how to produce an offline-capable Windows installer for **FileConverter.App**. The installer is based on the WiX Toolset v4 and produces an MSI that bundles the published application together with FFmpeg binaries.

## Prerequisites

- Windows 10/11 or a Windows build agent
- .NET SDK 8.0 or newer
- PowerShell 7 (PowerShell Core)
- WiX Toolset SDK 4.x (`dotnet workload install wix`) or installed through the WiX Toolset MSI
- Internet access for the initial FFmpeg download (binaries are cached afterwards)

## Step-by-step build

1. **Restore FFmpeg binaries**

   ```powershell
   ./scripts/acquire-ffmpeg.ps1
   ```

   The script downloads the latest `ffmpeg-release-essentials` archive from [`gyan.dev`](https://www.gyan.dev/ffmpeg/builds/) and extracts the contents into `Assets/ffmpeg`. All executables and runtime DLLs are copied.

2. **Publish the self-contained application and build the installer**

   ```powershell
   ./scripts/build-windows-installer.ps1 -Configuration Release -Version 1.3.0
   ```

   - Publishes `src/FileConverter.App` as a self-contained, single-file executable for `win-x64`
   - Copies FFmpeg assets into the publish directory
   - Generates WiX fragments for all payload files
   - Builds the MSI via WiX and places the output under `dist/installer`

   The script accepts optional parameters:

   | Parameter | Description |
   |-----------|-------------|
   | `-Configuration` | `Debug` or `Release` (defaults to `Release`) |
   | `-Version` | Overrides the semantic version pushed into the MSI and publish step |
   | `-PublishRuntime` | Overrides the runtime identifier (`win-x64` by default) |
   | `-SkipAcquireFfmpeg` | Skips the FFmpeg download step if assets are already present |

3. **(Optional) Code signing**

   If you want to sign the produced MSI, provide the following environment variables before invoking the build script:

   ```powershell
   $env:FILECONVERTER_CODESIGN_CERT_PATH = 'C:\secrets\code_signing.pfx'
   $env:FILECONVERTER_CODESIGN_CERT_PASSWORD = 'super-secret'
   $env:FILECONVERTER_CODESIGN_TIMESTAMP_URL = 'http://timestamp.digicert.com'
   ```

   When these variables are set and `signtool.exe` is available on `PATH`, the script will sign the MSI automatically. If they are not present, the MSI remains unsigned which is ideal for local development.

## Versioning strategy

- The repository uses semantic versioning. `Directory.Build.props` defines the default `VersionPrefix` (`1.0.0`).
- The effective build version is determined in the following order:
  1. `-Version` parameter passed to the build script
  2. `FILECONVERTER_VERSION` environment variable
  3. The `VersionPrefix` value in `Directory.Build.props`
- The version is injected both into the published executable and the MSI metadata, ensuring consistent upgrades.

## Upgrade and identity

- `FileConverter.App.Installer.wixproj` defines stable `ProductCode` and `UpgradeCode` GUIDs.
- WiX is configured for a `MajorUpgrade` which automatically removes previous versions when newer builds are installed.
- Start menu and desktop shortcuts are created for the installed executable.

## Output layout

After running the build script you will find:

```
dist/
├── installer/
│   └── FileConverter.App.Setup.msi
└── publish/
    └── FileConverter.App/
        ├── FileConverter.App.exe
        └── ffmpeg/
            ├── ffmpeg.exe
            ├── ffprobe.exe
            ├── ffplay.exe
            └── *.dll
```

The `dist/installer` contents can be attached to releases or distributed directly. The publish directory is kept for troubleshooting and verification.

## Installer behaviour

- The MSI installs under `%ProgramFiles%\FileConverter`
- FFmpeg binaries are deployed to `%ProgramFiles%\FileConverter\ffmpeg`
- Shortcuts are created under the Start menu (`FileConverter\FileConverter.lnk`) and on the user's desktop
- The ARP entry includes the product icon located at `Assets/icon.ico`

## Optional customisations

- Add file associations by extending `Product.wxs` with additional `<ProgId>` and `<Extension>` elements.
- Include additional resources (documentation, presets, etc.) by placing them in `dist/publish/FileConverter.App` before running the WiX build step; the generator will automatically pick them up.

## Troubleshooting

- **FFmpeg directory missing:** Make sure `acquire-ffmpeg.ps1` has been executed successfully before building the installer.
- **WiX build errors:** Verify the WiX workload is installed (`dotnet workload install wix`) and that `.wixproj` SDK reference resolves.
- **Installer unsigned:** Confirm `signtool.exe` is part of the Windows SDK and accessible through the `PATH` environment variable.

Feel free to adapt the scripts for CI usage (Azure DevOps, GitHub Actions, etc.) by invoking them from Windows-based runners.
