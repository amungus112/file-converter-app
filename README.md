# Offline Preview Desktop Experience

This repository contains a Windows desktop application that provides offline previews for media queued for review. The experience is optimised for environments without internet access and focuses on fast, cached previews, actionable diagnostics, and no telemetry.

## Features

- **Category-aware preview providers**
  - Images are resized to thumbnails with [ImageSharp](https://sixlabors.com/products/imagesharp/)
  - PDFs render the first page to bitmap via [Magick.NET](https://github.com/dlemstra/Magick.NET) with structural metadata from iTextSharp
  - Audio extracts a short 10 second clip with [NAudio](https://github.com/naudio/NAudio) and falls back to rich metadata snapshots when decoding is unavailable
  - Video generates poster frames (when supported) and metadata summaries using Magick.NET and TagLib#
- **Reusable preview pane control** bound to the currently selected queue item with graceful messaging for unsupported or failed previews
- **Session-scoped preview caching** to eliminate repeated conversions, with on-exit cleanup and diagnostics that include cached artefacts
- **Enhanced logging and diagnostics** featuring file-based logs, friendly exception dialogs, and an exportable session report with zero telemetry

## Getting Started

### Prerequisites

- Windows 10 or later
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.8+) or JetBrains Rider (optional, for development)

The application targets `net8.0-windows` and relies on Desktop Runtime features (WPF, Media Foundation). Run the following to restore dependencies and build:

```powershell
# from the repository root
cd OfflinePreviewApp

# Restore NuGet packages
msbuild OfflinePreviewApp.csproj -t:Restore

# Build the application
msbuild OfflinePreviewApp.csproj -p:Configuration=Release
```

### Queue Folder Layout

At runtime the application watches the `queue` directory located next to the executable. Populate this folder with files you would like to preview:

```
OfflinePreviewApp.exe
queue/
  sample.pdf
  landscape.jpg
  voiceover.mp3
  demo.mp4
```

Launch the application and the queue list on the left will populate automatically. Selecting an item drives the preview pane on the right.

### Supported Formats

| Category | Extensions | Preview Output | Notes |
| --- | --- | --- | --- |
| Images | `.jpg`, `.jpeg`, `.png`, `.gif`, `.bmp`, `.tiff`, `.tif`, `.webp` | Raster thumbnail (PNG) with original and scaled dimensions | Thumbnails capped at 512px on the longest edge |
| PDF | `.pdf` | First page rendered to PNG + page count metadata | Requires Ghostscript-compatible environment for Magick.NET rasterisation |
| Audio | `.mp3`, `.wav`, `.wma`, `.aac`, `.flac`, `.ogg`, `.m4a` | 10s PCM clip + metadata snapshot | Media Foundation must support the codec. Falls back to metadata-only previews when decoding fails |
| Video | `.mp4`, `.mov`, `.avi`, `.mkv`, `.wmv`, `.m4v`, `.webm` | Poster frame (if extractable) + metadata snapshot | Poster capture depends on Magick.NET support for the container. Metadata is always emitted |
| Other | Any unlisted extension | Unsupported preview message | The preview pane shows a friendly fallback with guidance |

### Preview Caching

All generated artefacts are cached per-session under the user temp directory (`%TEMP%\OfflinePreviewApp\{session}`) and are deleted when the application exits. Unsupported or failed previews are never cached, ensuring subsequent attempts rerun the provider.

### Logging & Diagnostics

- Logs are written to `logs/offline-preview-YYYYMMDD_HHMMSS.log` next to the executable
- Unhandled exceptions surface a dialog that links directly to the active log file
- **Session ▸ Export Diagnostics…** produces a zip archive containing:
  - The current log set
  - A queue snapshot (paths, categories, timestamps)
  - All cached preview artefacts

No telemetry is ever recorded or transmitted.

## Offline Deployment Recipe

1. Restore and build in a connected environment using the steps above
2. Copy the `OfflinePreviewApp.exe`, dependent assemblies (from `bin/Release/net8.0-windows`), and the `queue` folder template onto the offline workstation
3. Pre-populate the `queue` directory with source files or provide instructions for operators to drop inputs there
4. (Optional) Ship the `logs` directory empty to preserve structure; it will auto-populate on first launch
5. Run `OfflinePreviewApp.exe` — the session is entirely self-contained and requires no external services

## Preview Limitations

- Audio clip extraction depends on Windows Media Foundation codecs; proprietary formats without decoders will fall back to metadata snapshots
- Video poster frames require Magick.NET FFmpeg delegates. When not available the preview pane presents metadata only
- PDF rendering may be slower for encrypted or extremely large documents; these still honour the caching layer to minimise repeat work
- Animated images (e.g., GIF) are rendered as a static first frame

## Development Notes

- The `PreviewPane` control is reusable—set its `DataContext` to a `PreviewPaneViewModel`
- Preview providers implement `IPreviewProvider` and are registered in `PreviewManager`
- Extend support for new formats by creating a provider and updating the `QueueItem` categorisation logic
- Diagnostics rely on `DiagnosticsManager`; extending reports is as simple as appending new files to the working directory before compression

For questions or enhancements, open an issue or create a pull request. Enjoy the offline preview experience!
