# FileConverter Installer Bundle

This repository packages the FileConverter .NET 8 application together with a GUI-based Windows installer built with [Inno Setup](https://jrsoftware.org/isinfo.php). The installer delivers a familiar wizard experience (welcome, licence, install location, progress, finish) and bundles every dependency that the application needs – including the .NET runtime, FFmpeg, ImageSharp, Magick.NET native libraries, iTextSharp, DocX, and the Microsoft Visual C++ redistributable.

The end result is a single `FileConverterSetup.exe` that can be double-clicked on a clean Windows 10/11 machine to install the app with no prerequisite software and without touching the terminal.

## Contents

- `FileConverter.sln` – solution entry point for the application code.
- `src/FileConverter.App` – .NET 8 self-contained console host with references to all runtime dependencies.
- `build/download_dependencies.ps1` – downloads the exact FFmpeg build and VC++ redistributable required by the installer.
- `build/pack_installer.ps1` – orchestrates dependency download, self-contained publish, and Inno Setup compilation.
- `installer/FileConverterSetup.iss` – Inno Setup script that builds the graphical installer (welcome, licence, install directory, progress, and completion screens).
- `installer/license.rtf` – licence text displayed in the installer wizard.
- `third_party` – staging area for downloaded payloads (ignored by git except for placeholder files).

## Prerequisites (Windows host)

1. **.NET 8 SDK** – required to publish the application as a self-contained binary bundle.
2. **Inno Setup 6 (or later)** – provides the `iscc.exe` compiler used to build the installer.
3. **PowerShell 5.1+ or PowerShell 7+** – runs the helper scripts (PowerShell Core is recommended).
4. Internet access for the first run to download FFmpeg and the Visual C++ redistributable.

> The scripts are intended to run on a Windows host. They will not execute inside this Linux-based CI environment because they rely on Windows-only toolchains.

## Building the installer

1. Open an elevated PowerShell prompt on Windows 10/11.
2. Clone this repository and change into its root directory.
3. Run the packaging script:

   ```powershell
   pwsh ./build/pack_installer.ps1 -Configuration Release -RuntimeIdentifier win-x64 -Version 1.0.0
   ```

   - Downloads FFmpeg 6.1.1 Essentials build and the latest Microsoft VC++ redistributable.
   - Publishes the FileConverter app as a single-file, self-contained .NET 8 executable (including the runtime).
   - Copies FFmpeg binaries and the redistributable alongside the published output.
   - Calls `iscc.exe` to build `FileConverterSetup.exe` with modern wizard screens, Start menu + desktop shortcuts, an uninstaller, and automated redistributable installation when required.

4. Grab the installer from the generated `artifacts` folder:

   - `artifacts/publish/win-x64/` – staging output from `dotnet publish` (self-contained app + dependencies).
   - `artifacts/FileConverterSetup.exe` – the final installer ready for distribution.

## Installer experience

- **Welcome** → **Licence** → **Install Folder** → **Installation progress** → **Finish** screens using Inno Setup's modern wizard.
- Automatically creates Program Files directory, Start menu entry, and optional desktop shortcut.
- Registers a standard Windows uninstaller entry.
- Installs the Microsoft Visual C++ redistributable silently (if not already installed).
- Deploys the full FFmpeg toolchain (`ffmpeg`, `ffprobe`, presets) under the application folder.
- Ships as a single file (`FileConverterSetup.exe`, typically 50–150 MB depending on FFmpeg release).

## Updating dependency versions

- FFmpeg version and download source are defined in `build/download_dependencies.ps1` (`$ffmpegVersion` and `$ffmpegUrl`).
- The Visual C++ redistributable uses the evergreen Microsoft download endpoint.
- .NET package versions are pinned inside `src/FileConverter.App/FileConverter.App.csproj`.

Adjust the variables/packages as required, then rerun the packaging script.

## Testing on a clean machine

1. Provision a fresh Windows 10/11 virtual machine.
2. Copy across `FileConverterSetup.exe`.
3. Double-click the installer and follow the wizard (no terminal required).
4. Launch the FileConverter app from the completion screen or Start menu – it will confirm that all bundled libraries are available.

The application currently contains lightweight "sanity check" interactions with each dependency so the single-file publish keeps them intact. Replace the placeholder logic in `Program.cs` with real conversion workflows as the product evolves.
