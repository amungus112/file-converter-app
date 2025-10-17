# FileConverter - Universal File Converter for Windows

A professional Windows desktop application with a traditional GUI installer for converting files between various formats. Built with .NET 8 and packaged using Inno Setup.

## Features

### Application Features
- **Universal File Conversion**: Convert between multiple file formats
  - Images: PNG, JPEG, BMP, GIF, TIFF
  - Documents: PDF, DOCX, TXT
  - Video: MP4, AVI, MOV, WMV
  - Audio: MP3, WAV, FLAC, AAC
- **Modern Windows Forms GUI**: Clean, intuitive interface
- **Local Processing**: All conversions happen on your computer - no internet required
- **Fast & Efficient**: Optimized performance with progress feedback

### Installer Features
- **Traditional Visual Wizard**: Classic Windows installer experience
  - Welcome screen
  - License agreement page
  - Installation directory selection
  - Progress indicator
  - Completion page with launch option
- **Self-Contained Deployment**: Bundles entire .NET 8 runtime (no prerequisites)
- **Complete Dependency Bundling**:
  - .NET 8 Runtime (fully embedded)
  - FFmpeg binaries for media conversion
  - ImageSharp for image processing
  - Magick.NET native libraries
  - iTextSharp for PDF handling
  - DocX for Word documents
  - All Visual C++ redistributables
- **Professional Integration**:
  - Start Menu shortcuts
  - Optional Desktop shortcut
  - Optional Quick Launch icon
  - Uninstaller registration in Windows Settings
  - Clean uninstall support
- **Zero Technical Knowledge Required**: 
  - Double-click FileConverterSetup.exe
  - Click "Next" through wizard
  - Application installs and runs like any Windows app

## System Requirements

- **Operating System**: Windows 10 or Windows 11 (64-bit)
- **Disk Space**: ~150 MB (includes bundled .NET runtime)
- **RAM**: 512 MB minimum
- **Prerequisites**: NONE - Everything is bundled!

## Installation

### End Users (Installing the Application)

1. Download `FileConverterSetup.exe`
2. Double-click the installer
3. Follow the visual wizard:
   - Click "Next" on Welcome screen
   - Accept license agreement
   - Choose installation directory (or keep default)
   - Select shortcut options
   - Click "Install"
   - Wait for installation to complete
   - Optionally launch the application
4. Done! The application appears in your Start menu

**No PowerShell, no command line, no technical knowledge needed!**

### Developers (Building the Installer)

#### Prerequisites for Building
- .NET 8 SDK
- [Inno Setup 6](https://jrsoftware.org/isinfo.php) (Windows only)
- Git (optional)

#### Build Instructions

**On Windows:**

```powershell
# Clone the repository
git clone <repository-url>
cd FileConverter

# Run the build script
.\build.ps1

# The installer will be created at: output\FileConverterSetup.exe
```

**On Linux/macOS (Cross-compilation):**

```bash
# Clone the repository
git clone <repository-url>
cd FileConverter

# Publish the application
./build.sh

# Transfer published files to Windows
# On Windows, install Inno Setup and run:
# - Open installer\FileConverterSetup.iss in Inno Setup
# - Click "Compile" 
# - Or run: build.ps1
```

## Project Structure

```
FileConverter/
├── src/
│   └── FileConverter/           # Main .NET application
│       ├── FileConverter.csproj # Project file (self-contained config)
│       ├── Program.cs           # Application entry point
│       ├── MainForm.cs          # Windows Forms GUI
│       └── icon.ico             # Application icon
├── installer/
│   ├── FileConverterSetup.iss   # Inno Setup script (GUI wizard config)
│   └── resources/               # Installer resources
│       ├── LICENSE.txt          # License shown in wizard
│       ├── README.txt           # Info shown in wizard
│       ├── setup-icon.ico       # Installer icon
│       ├── wizard-large.bmp     # Wizard sidebar image
│       └── wizard-small.bmp     # Wizard header image
├── publish/                     # Published application (generated)
├── output/                      # Final installer output (generated)
├── build.ps1                    # Windows build script
├── build.sh                     # Linux/macOS build script
└── README.md                    # This file
```

## Technical Details

### Self-Contained Deployment
The application uses .NET 8's self-contained deployment model:
- **RuntimeIdentifier**: `win-x64`
- **SelfContained**: `true`
- **PublishSingleFile**: `false` (for better compatibility)
- **PublishTrimmed**: `false` (includes full runtime)
- **IncludeNativeLibrariesForSelfExtract**: `true`

This means the entire .NET 8 runtime is bundled with the application. Users do NOT need to install .NET separately.

### Dependencies Bundled
All NuGet packages and their native dependencies are included:

| Package | Purpose | License |
|---------|---------|---------|
| SixLabors.ImageSharp | Image processing | Apache 2.0 |
| Magick.NET-Q16-AnyCPU | Advanced image operations | Apache 2.0 |
| iTextSharp.LGPLv2.Core | PDF handling | LGPL v2 |
| DocX | Word document processing | MIT |
| Xabe.FFmpeg | Media conversion | MIT |

### Inno Setup Configuration
The installer uses Inno Setup 6 with:
- **Modern wizard style**: Visual interface with progress bars
- **LZMA2 compression**: Maximum compression for smaller installer size
- **Admin privileges**: Required for Program Files installation
- **Uninstall support**: Full uninstaller with registry cleanup
- **Custom pages**: Welcome, license, directory selection, progress, completion

### Installer Size
Expected installer size: **50-150 MB**
- .NET 8 Runtime: ~50 MB
- Application + Libraries: ~20-30 MB
- FFmpeg binaries: ~30-50 MB
- Compressed with LZMA2

## Usage

1. Launch FileConverter from Start menu or desktop shortcut
2. Click "Browse..." to select a file
3. Choose output format from dropdown
4. Click "Convert File"
5. Wait for conversion to complete
6. Converted file saved in same directory as original

## Building Custom Installers

### Customizing the Wizard
Edit `installer/FileConverterSetup.iss`:

```pascal
; Change application name
#define MyAppName "YourAppName"

; Change version
#define MyAppVersion "2.0.0"

; Customize wizard images
WizardImageFile=resources\custom-wizard-large.bmp
WizardSmallImageFile=resources\custom-wizard-small.bmp

; Add custom pages
[Code]
procedure InitializeWizard;
begin
  // Add custom wizard pages here
end;
```

### Adding Files
To bundle additional files:

```pascal
[Files]
Source: "path\to\your\files\*"; DestDir: "{app}\subfolder"; Flags: ignoreversion
```

### Custom Icons
Replace the placeholder icon files in `installer/resources/`:
- `setup-icon.ico`: Installer icon (32x32 or 48x48)
- `wizard-large.bmp`: Sidebar image (164x314 pixels)
- `wizard-small.bmp`: Header image (55x55 pixels)

## Testing on Clean Windows

To properly test the installer:

1. Use a clean Windows 10/11 VM or fresh installation
2. Ensure .NET is NOT pre-installed
3. Copy `FileConverterSetup.exe` to the VM
4. Double-click and complete wizard
5. Verify:
   - Application launches from Start menu
   - Desktop shortcut works (if selected)
   - All conversions work correctly
   - Uninstaller appears in Windows Settings
   - Uninstall removes all files and registry entries

## Troubleshooting

### Build Issues
- **dotnet not found**: Install .NET 8 SDK
- **Inno Setup not found**: Install from https://jrsoftware.org/isinfo.php
- **Missing dependencies**: Run `dotnet restore` in src/FileConverter

### Installer Issues
- **Large file size**: Normal for self-contained apps with bundled runtime
- **Admin rights required**: Needed to install to Program Files
- **Antivirus warnings**: Common for new installers; sign with code certificate for production

### Runtime Issues
- **Missing FFmpeg**: Ensure FFmpeg binaries are in `libs/ffmpeg` directory
- **Conversion errors**: Check file format compatibility
- **Performance**: Close other applications if system is low on memory

## License

This project is licensed under the MIT License. See `installer/resources/LICENSE.txt` for details.

Third-party components have their own licenses:
- .NET Runtime: MIT License (Microsoft)
- ImageSharp: Apache 2.0 License
- Magick.NET: Apache 2.0 License
- iTextSharp: LGPL v2 License
- DocX: MIT License
- FFmpeg: LGPL v2.1 License

## Contributing

Contributions are welcome! Please:
1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

## Support

For issues, questions, or feature requests:
- Open an issue on GitHub
- Email: support@fileconverter.example.com
- Website: https://fileconverter.example.com

## Changelog

### Version 1.0.0 (2025)
- Initial release
- Support for image, document, video, and audio conversion
- Traditional Windows GUI installer with Inno Setup
- Self-contained .NET 8 deployment
- All dependencies bundled
- Start menu and desktop shortcuts
- Uninstaller support

## Acknowledgments

Built with:
- [.NET 8](https://dotnet.microsoft.com/) - Microsoft's cross-platform framework
- [Inno Setup](https://jrsoftware.org/isinfo.php) - Jordan Russell's installer creator
- [ImageSharp](https://sixlabors.com/) - High-performance image processing
- [FFmpeg](https://ffmpeg.org/) - Multimedia framework
- All the amazing open-source libraries that make this possible!

---

**Made with ❤️ for Windows users who prefer traditional GUI installers**
