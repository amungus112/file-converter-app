# FileConverter

A portable Windows x64 file conversion utility that ships as a single self-contained executable. The generated `FileConverter.exe` bundles the .NET runtime, FFmpeg binaries, and all required third-party libraries so that users can download, extract, and run the application immediately with no installation.

## Features

- **Self-contained** .NET 8 build targeting `win-x64`
- Includes FFmpeg alongside the executable for video conversions
- Bundles ImageSharp, Magick.NET, iTextSharp, and DocX libraries for common conversion scenarios
- Settings stored next to the executable when possible (portable mode) or in `%LOCALAPPDATA%\FileConverter\settings.json`
- Simple command-line interface for image, video, and DOCX → PDF conversions

## Getting started

1. Download the published archive (`FileConverter.zip`).
2. Extract the ZIP to any folder (Desktop, Downloads, USB drive, etc.).
3. Double-click `FileConverter.exe`.
4. Run commands such as:
   ```powershell
   FileConverter.exe convert-image --input input.jpg --output output --format webp
   FileConverter.exe convert-video --input demo.mov --output output --format mp4
   FileConverter.exe convert-docx --input report.docx --output output
   ```

No additional prerequisites are required on Windows 10/11.

## Building a portable release

> Requirements: .NET 8 SDK, PowerShell 7+ (or Windows PowerShell 5.1) **or** Bash with `curl`, `unzip`, and `zip` utilities.

Two helper scripts are provided under the `scripts/` directory. They automatically download the official FFmpeg binaries, publish the application as a self-contained executable, and produce a ready-to-distribute ZIP.

### Windows (PowerShell)

```powershell
scripts/publish-win-x64.ps1
```

### macOS/Linux (Bash)

```bash
./scripts/publish-win-x64.sh
```

Both scripts perform the following steps:

1. Download the FFmpeg essentials build (if not already cached) and stage `ffmpeg.exe` under `src/FileConverter/Assets/ffmpeg/win-x64/`.
2. Run `dotnet publish` with `SelfContained=true`, `PublishSingleFile=true`, and `RuntimeIdentifier=win-x64`.
3. Bundle all runtime files, third-party libraries, and FFmpeg into the publish output.
4. Package the publish folder into `artifacts/FileConverter.zip` ready for distribution.

The resulting ZIP contains:

- `FileConverter.exe`
- `ffmpeg/ffmpeg.exe`
- Any additional dependency files required by the self-contained runtime

## Testing on a clean Windows machine

1. Copy `FileConverter.zip` to the target machine.
2. Extract the archive to a writable directory.
3. Run `FileConverter.exe` via double-click or Command Prompt.
4. Execute a sample command, e.g.
   ```cmd
   FileConverter.exe convert-video --input sample.mov --output output --format mp4
   ```
5. Verify that the conversion succeeds without installing any prerequisites.

## Settings storage

- The application prefers to keep `FileConverter.settings.json` next to the executable for full portability.
- When the executable directory is read-only, the settings fall back to `%LOCALAPPDATA%\FileConverter\settings.json`.

Use `FileConverter.exe show-settings` to view the current values and storage location. Reset with `FileConverter.exe reset-settings`.

## Project structure

```
├── FileConverter.sln
├── README.md
├── scripts
│   ├── publish-win-x64.ps1
│   └── publish-win-x64.sh
└── src
    └── FileConverter
        ├── FileConverter.csproj
        ├── Program.cs
        ├── appsettings.json
        ├── Models
        │   └── UserSettings.cs
        ├── Services
        │   └── SettingsService.cs
        ├── Converters
        │   ├── DocumentConversionService.cs
        │   ├── ImageConversionService.cs
        │   └── VideoConversionService.cs
        └── Assets
            └── ffmpeg
                └── win-x64
                    └── .gitkeep
```

## License

This project includes dependencies distributed under their respective licenses. Ensure you comply with the FFmpeg and third-party library licensing requirements when distributing the application.
