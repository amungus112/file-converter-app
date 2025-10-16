# FileConverter Installer

This repository packages the FileConverter .NET application with a one-click Windows installer that includes FFmpeg. The installer is designed so that a user on an offline Windows machine can deploy the app without additional downloads.

## Overview

- **Technology stack**: .NET 8 self-contained (win-x64)
- **Installer**: Inno Setup 6 with a modern wizard UI
- **Third-party dependency**: FFmpeg binaries bundled locally with the installer output

The default installer output is `dist/FileConverterSetup.exe`.

## Prerequisites

Run the build scripts on a Windows machine with the following tools installed:

1. **.NET 8 SDK** – required to restore and publish the application.
2. **PowerShell 7+** (or Windows PowerShell 5.1) – required to execute the helper scripts.
3. **Inno Setup 6** – needed to compile the installer (`ISCC.exe`).

> The repository includes PowerShell scripts that automate publishing, downloading FFmpeg, and compiling the installer. All downloads happen at build time to keep the Git repository lightweight while producing a fully offline installer.

## Building the installer

1. Clone the repository on a Windows workstation.
2. Open a PowerShell terminal in the repository root.
3. Run the installer build script:

   ```powershell
   pwsh -ExecutionPolicy Bypass -File .\scripts\build-installer.ps1
   ```

   Optional parameters:

   - `-Configuration`: Build configuration (`Release` by default).
   - `-RuntimeIdentifier`: Runtime RID, defaults to `win-x64`.
   - `-FfmpegVersion`: Override the FFmpeg package version (default `6.1.1`).
   - `-FfmpegFlavor`: `full_build` (default) or `essentials_build` from gyan.dev.
   - `-FfmpegSha256`: Provide the expected SHA-256 hash to validate the downloaded FFmpeg archive.
   - `-InnoSetupCompilerPath`: Custom path to `ISCC.exe` when Inno Setup is installed elsewhere.
   - `-SkipInstaller`: Publish binaries and download FFmpeg without running the Inno Setup compiler.

4. On success you will find the following artifacts:

   - `publish/` – self-contained FileConverter binaries plus FFmpeg payload.
   - `dist/FileConverterSetup.exe` – the single-file installer ready for distribution.

The build workflow performs the following steps:

1. Restores and publishes `src/FileConverter.App` as a self-contained `win-x64` build.
2. Downloads the selected FFmpeg release (with optional hash validation) and stages the binaries inside `publish/ffmpeg`.
3. Compiles the `installer/FileConverterSetup.iss` script via `ISCC.exe`, embedding every file in `publish/`.

## Running the application

After installation, launch **FileConverter** from the Start menu or desktop shortcut. The executable bundles FFmpeg and passes any arguments directly to `ffmpeg.exe`. If you run `FileConverter.App.exe` without arguments, it confirms that the FFmpeg payload is present and displays sample usage instructions.

## Upgrading & uninstall

- The installer uses a fixed `AppId` so that upgrading with a newer installer will replace existing files in place while preserving the uninstall entry.
- Windows Add/Remove Programs displays FileConverter with the configured icon and metadata.
- Desktop or Start menu shortcuts are recreated during upgrades.

To uninstall, use **Settings → Apps → Installed Apps** (Windows 11) or **Control Panel → Programs and Features** (Windows 10) and remove **FileConverter**.

## Offline verification checklist

To confirm the installer works on a clean/offline machine:

1. Copy `dist/FileConverterSetup.exe` to the target computer (via USB or other offline media).
2. Run the installer. Accept the license, choose the install location, and complete the wizard.
3. Launch FileConverter. With no internet connectivity, it should report that FFmpeg binaries are available.
4. (Optional) Execute a simple conversion, e.g.

   ```powershell
   FileConverter.App.exe -i input.mp4 -codec copy output.mp4
   ```

   This command should succeed, demonstrating that FFmpeg shipped with the installer.

## Troubleshooting

- **Inno Setup compiler not found** – Install Inno Setup 6 or pass `-InnoSetupCompilerPath` to `build-installer.ps1`.
- **FFmpeg download blocked** – Supply an alternate mirror via `scripts/download-ffmpeg.ps1` parameters or pre-stage the archive in `cache/ffmpeg`.
- **Installer rebuild without download** – Delete `cache/ffmpeg/*.zip` to force a fresh download.

## Repository layout

```
Assets/                       -> Branding assets (application icon)
installer/FileConverterSetup.iss  -> Inno Setup configuration
scripts/build-installer.ps1    -> Orchestrates publish + installer compilation
scripts/download-ffmpeg.ps1    -> Retrieves FFmpeg release archives
src/FileConverter.App/         -> .NET 8 application entry point
```

Feel free to adapt the scripts to plug in real conversion workflows or GUI front-ends; the installer infrastructure is ready to package any files placed in the `publish/` directory.
