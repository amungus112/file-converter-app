# File Converter Desktop Solution

This repository contains the scaffolding for a Windows desktop file conversion utility composed of a WPF front-end (`FileConverter.App`) and a core library (`FileConverter.Core`) that will host the conversion pipeline and infrastructure.

## Getting Started

### Prerequisites

- **Windows 10/11** with the .NET 6.0 (or later) SDK installed.
- **Visual Studio 2022** with the following workloads:
  - *.NET desktop development*
  - *Desktop development with C++* (required by some native dependencies such as Magick.NET)
- Optional: FFmpeg command-line utilities for audio/video conversions.

### Setup Steps

1. Clone the repository and open the `FileConverter.sln` solution in Visual Studio 2022 or later.
2. Restore NuGet packages. Visual Studio will do this automatically on first load.
3. Build the solution. The `FileConverter.App` project targets `net6.0-windows`, is configured for x64, and publishes as a self-contained offline deployment (`win-x64`).
4. (Optional) Configure logging and converter settings by editing `src/FileConverter.App/appsettings.json`.

### FFmpeg Binaries

Some planned converters rely on FFmpeg. You can acquire FFmpeg binaries using one of the following methods:

- Download an official build from [https://ffmpeg.org/download.html](https://ffmpeg.org/download.html) and extract it to a known location.
- Use the Windows package manager (`winget install Gyan.FFmpeg.Full`) or Chocolatey (`choco install ffmpeg`).

After installing FFmpeg, update the `FileConverter:Ffmpeg:ExecutablePath` setting in `appsettings.json` with the full path to the `ffmpeg.exe` binary. The application will use this configuration when orchestrating conversions.

## Project Structure

```
FileConverter.sln
└── src
    ├── FileConverter.App           # WPF desktop front-end
    │   ├── App.xaml                # Application bootstrapper hooked into DI and logging
    │   ├── appsettings.json        # Configuration for logging and infrastructure
    │   ├── Assets/                 # Placeholder static resources
    │   ├── Converters/             # UI value converters
    │   ├── Services/               # Application-specific service layer
    │   ├── ViewModels/             # MVVM layer powered by CommunityToolkit.Mvvm
    │   └── Views/                  # WPF views (e.g. MainWindow)
    └── FileConverter.Core          # Core conversion contracts and infrastructure
        ├── Converters/             # Converter interfaces and future implementations
        ├── DependencyInjection/    # Extension methods for wiring dependencies
        ├── Models/                 # Shared DTOs and result models
        └── Services/               # Conversion orchestration services
```

The solution is intentionally minimal to unblock downstream development. Contracts, models, and service registration are in place to allow future converter implementations to plug into the dependency injection container.

## Next Steps

- Implement concrete `IFileConverter` implementations inside the `FileConverter.Core.Converters` namespace.
- Flesh out the WPF view model and views to expose conversion workflows to end users.
- Extend configuration handling and add richer logging/telemetry as requirements are finalized.
