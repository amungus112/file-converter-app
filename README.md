# FileConverter Self-Contained Installer

This repository packages the FileConverter application as a fully self-contained
Windows installer with zero external prerequisites. The build pipeline produces
a single `FileConverterSetup.exe` that bundles the .NET runtime, native
libraries, FFmpeg binaries, and the Microsoft Visual C++ redistributable.

## Prerequisites

To build the installer you need a Windows 10/11 machine with:

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- [NSIS 3.09+](https://nsis.sourceforge.io/Download) with `makensis.exe` on the `PATH`
- PowerShell 5.1 or later (PowerShell 7 is also supported)
- Internet access (for downloading FFmpeg and the Visual C++ redistributable)

No framework installations are required on the target machines where the
installer will be executed.

## Building the Installer

```powershell
# From the repository root (e.g. C:\src\FileConverter)
powershell -ExecutionPolicy Bypass -File .\installer\build-installer.ps1
```

The script performs the following steps:

1. Publishes the FileConverter project in self-contained mode for `win-x64`,
   generating a single-file executable with the .NET runtime embedded.
2. Downloads the latest FFmpeg Windows essentials build and stages the binaries
   alongside the published output.
3. Downloads the Microsoft Visual C++ redistributable and includes it in the
   payload so that native dependencies like Magick.NET work on a fresh system.
4. Compiles the NSIS script located at `installer/FileConverterInstaller.nsi`
   into `artifacts/installer/FileConverterSetup.exe`.

Pass `-Version`, `-Configuration`, or `-Runtime` to the PowerShell script to
customise the build. Use `-SkipNsis` to stop after staging the publish output.

## Installer Behaviour

- Presents a standard welcome/license/directory wizard.
- Installs into `Program Files\FileConverter` by default.
- Creates Start Menu and Desktop shortcuts.
- Executes the Visual C++ redistributable silently (if required).
- Registers an uninstaller entry in *Programs & Features*.
- Ships FFmpeg, Magick.NET native binaries, ImageSharp, iText7, DocX, and all
  other managed dependencies as part of the payload.

## Testing on a Clean Machine

1. Spin up a fresh Windows 10/11 VM with no workloads installed.
2. Copy `artifacts/installer/FileConverterSetup.exe` onto the VM.
3. Run the installer, accept the license, and keep the default path.
4. Launch FileConverter from the Start Menu or Desktop shortcut.
5. Confirm the application starts without requesting additional downloads.

For repeatability, the build artifacts are isolated under `artifacts/` and can
be safely deleted between runs.
