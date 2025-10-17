# Deployment Guide

Complete guide for deploying FileConverter to end users.

## Overview

FileConverter uses a **self-contained deployment** model, meaning:
- ✅ Entire .NET 8 runtime is bundled (~50 MB)
- ✅ No prerequisites needed on target machines
- ✅ Works on fresh Windows 10/11 installations
- ✅ Single installer file (FileConverterSetup.exe)
- ✅ Traditional GUI wizard experience

## Deployment Package Contents

The `FileConverterSetup.exe` installer includes:

### .NET Runtime (Self-Contained)
- Complete .NET 8.0 runtime for Windows x64
- ~471 DLL files
- Size: ~50-70 MB

### Application Files
- `FileConverter.exe` - Main application
- `FileConverter.dll` - Application assembly
- Configuration files

### Dependencies
- **SixLabors.ImageSharp** - Image processing
- **Magick.NET** - Advanced image operations
  - `Magick.NET-Q16-AnyCPU.dll`
  - `Magick.Native-Q16-x64.dll` (~23 MB)
- **iTextSharp** - PDF handling
  - `BouncyCastle.Cryptography.dll` (~15 MB)
- **DocX** - Word document processing
- **Xabe.FFmpeg** - Media conversion wrapper

### Native Libraries
- DirectWrite libraries
- Windows Forms dependencies
- Visual C++ runtime components

### Total Size
- Published folder: ~220 MB uncompressed
- Installer (LZMA2 compressed): ~100-150 MB
- Installed size: ~220 MB on disk

## Building for Deployment

### Development Build

```bash
# Quick build for testing
dotnet build --configuration Debug
```

### Release Build

```bash
# Optimized build for production
dotnet build --configuration Release
```

### Self-Contained Publish

```bash
# Publish with bundled .NET runtime
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output publish
```

Or use the automated scripts:

**Windows:**
```powershell
.\build.ps1
```

**Linux/macOS:**
```bash
./build.sh
```

## Creating the Installer

### Prerequisites
- Windows machine
- Inno Setup 6 installed

### Steps

1. **Ensure published files exist:**
```powershell
dir publish
# Should contain FileConverter.exe and 470+ DLL files
```

2. **Compile installer:**
```powershell
# Automatic
.\build.ps1

# Or manual
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\FileConverterSetup.iss
```

3. **Output:**
```
output\FileConverterSetup.exe
```

## Distribution

### Direct Download
1. Upload `FileConverterSetup.exe` to:
   - GitHub Releases
   - Your website
   - Cloud storage (Dropbox, Google Drive, OneDrive)

2. Provide download link to users

3. Users download and run - simple!

### Enterprise Deployment

#### Group Policy Deployment
```batch
@echo off
REM Silent installation via GPO
\\server\share\FileConverterSetup.exe /VERYSILENT /SUPPRESSMSGBOXES /DIR="C:\Program Files\FileConverter"
```

#### SCCM/Intune Deployment
```batch
REM Create application package
FileConverterSetup.exe /VERYSILENT /SUPPRESSMSGBOXES /LOG="C:\Temp\FileConverter_Install.log"
```

#### Command-Line Options
- `/SILENT` - Silent install with progress
- `/VERYSILENT` - Completely silent
- `/SUPPRESSMSGBOXES` - No message boxes
- `/DIR="path"` - Custom install directory
- `/GROUP="name"` - Custom Start Menu folder
- `/NOICONS` - Don't create shortcuts
- `/TASKS="!desktopicon"` - Skip desktop icon

### Network Share
```batch
REM Install from network share
\\fileserver\software\FileConverter\FileConverterSetup.exe
```

## Installation Process (End User)

### Interactive Installation
1. User double-clicks `FileConverterSetup.exe`
2. Visual wizard opens
3. User clicks through pages:
   - Welcome → Next
   - License Agreement → Accept → Next
   - Information → Next
   - Install Location → Next
   - Start Menu Folder → Next
   - Additional Tasks → Next
   - Ready to Install → Install
   - Installation Progress (automatic)
   - Completion → Finish
4. Application ready in Start Menu

### Silent Installation
```batch
FileConverterSetup.exe /SILENT
```

### Installation Location
- Default: `C:\Program Files\FileConverter`
- User can customize during installation
- Enterprise can specify via `/DIR` parameter

### Shortcuts Created
- Start Menu: Always created
- Desktop: Optional (user choice)
- Quick Launch: Optional (user choice)

## Post-Installation

### What Gets Installed

```
C:\Program Files\FileConverter\
├── FileConverter.exe           (Main application)
├── FileConverter.dll
├── *.dll                       (471+ dependency DLLs)
├── libs\
│   └── ffmpeg\                 (FFmpeg binaries, if included)
└── uninstall\                  (Uninstaller files)

Start Menu:
C:\ProgramData\Microsoft\Windows\Start Menu\Programs\FileConverter\
├── FileConverter.lnk
└── Uninstall FileConverter.lnk

Desktop (if selected):
C:\Users\[Username]\Desktop\
└── FileConverter.lnk
```

### Registry Entries

```
HKEY_LOCAL_MACHINE\SOFTWARE\FileConverter\FileConverter
├── InstallPath = "C:\Program Files\FileConverter"
└── Version = "1.0.0"

HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{GUID}
├── DisplayName = "FileConverter"
├── DisplayVersion = "1.0.0"
├── Publisher = "FileConverter"
├── UninstallString = "..."
└── ... (other uninstall info)
```

## Uninstallation

### Method 1: Windows Settings
1. Open Windows Settings
2. Apps → Apps & features
3. Find "FileConverter"
4. Click "Uninstall"
5. Confirm in uninstall wizard

### Method 2: Start Menu
1. Open Start Menu
2. Navigate to FileConverter folder
3. Click "Uninstall FileConverter"

### Method 3: Command Line
```batch
"C:\Program Files\FileConverter\uninstall\unins000.exe" /SILENT
```

### What Gets Removed
- All application files
- All shortcuts (Start Menu, Desktop, Quick Launch)
- All registry entries
- Start Menu folder

## Updating

### Update Process
1. User runs new `FileConverterSetup.exe`
2. Installer detects existing installation
3. Prompts to uninstall old version
4. Installs new version

### In-Place Update
Users can install over existing version:
- Files are replaced
- Settings preserved (if any)
- Shortcuts updated

## Version Management

### Version Numbers
Format: `Major.Minor.Patch` (e.g., 1.0.0)

Update in:
1. `src/FileConverter/FileConverter.csproj`:
```xml
<Version>1.0.0</Version>
```

2. `installer/FileConverterSetup.iss`:
```pascal
#define MyAppVersion "1.0.0"
```

### Changelog
Maintain `CHANGELOG.md` with:
- Version number
- Release date
- Added features
- Fixed bugs
- Breaking changes

## Deployment Checklist

Before releasing:

- [ ] Update version numbers
- [ ] Update CHANGELOG.md
- [ ] Test on clean Windows VM
- [ ] Verify all conversions work
- [ ] Test installer wizard
- [ ] Test uninstaller
- [ ] Check file size reasonable
- [ ] Test on Windows 10 and 11
- [ ] Test silent installation
- [ ] Scan for viruses (VirusTotal)
- [ ] Sign with code certificate (production)
- [ ] Create release notes
- [ ] Upload to distribution platform
- [ ] Update download links
- [ ] Announce release

## Code Signing (Production)

For production releases, sign the installer to avoid Windows security warnings.

### Get Certificate
1. Purchase from Certificate Authority:
   - Sectigo (formerly Comodo)
   - DigiCert
   - GlobalSign

2. Or use EV Code Signing Certificate for better trust

### Sign Installer
```batch
REM Using signtool.exe from Windows SDK
signtool sign /f "certificate.pfx" /p "password" /t http://timestamp.digicert.com /fd SHA256 "FileConverterSetup.exe"
```

### Verify Signature
```batch
signtool verify /pa "FileConverterSetup.exe"
```

### Benefits
- No SmartScreen warnings
- Better user trust
- Professional appearance
- Required for some enterprises

## Troubleshooting Deployment

### Large File Size
**Normal!** Self-contained apps are larger because they include the runtime.

Comparison:
- Framework-dependent: ~10-20 MB (requires .NET pre-installed)
- Self-contained: ~100-150 MB (works everywhere)

Trade-off: Size vs. convenience

### Antivirus False Positives
- Submit to virus vendors as false positive
- Sign with code certificate
- Build reputation over time

### Installation Fails
- Ensure admin rights
- Check disk space (need ~300 MB free)
- Check Windows version (requires Win 10/11)
- Check architecture (must be 64-bit Windows)

### Application Won't Launch After Install
- Check Windows Event Viewer for errors
- Verify all DLLs present in install directory
- Check for conflicting software
- Try reinstalling

## Platform Requirements

### Minimum Requirements
- **OS**: Windows 10 (1607+) or Windows 11
- **Architecture**: x64 (64-bit)
- **RAM**: 512 MB (2 GB recommended)
- **Disk**: 300 MB free space
- **Privileges**: Admin rights for installation

### Tested Platforms
- ✅ Windows 10 Home/Pro/Enterprise (64-bit)
- ✅ Windows 11 Home/Pro/Enterprise (64-bit)
- ❌ Windows 7/8/8.1 (not supported)
- ❌ Windows 10 32-bit (not supported)
- ❌ Windows Server (may work but untested)

## Security Considerations

### Bundled Dependencies
- All dependencies scanned for vulnerabilities
- Update regularly to patch security issues
- Monitor security advisories

### User Data
- All processing happens locally
- No data sent to external servers
- No telemetry or analytics
- Privacy-focused

### Permissions
- Requires admin for installation (to Program Files)
- Runs as normal user after installation
- No special Windows permissions needed
- No network access required

## Support

### User Support Resources
- README.md - Basic information
- QUICKSTART.md - Quick start guide
- Built-in help in application
- GitHub Issues for bug reports

### Enterprise Support
- Email support available
- Custom deployment assistance
- Volume licensing (if applicable)
- Training materials

## Release Process

1. **Prepare Release**
   - Update version
   - Update documentation
   - Test thoroughly

2. **Build Installer**
   - Run build.ps1
   - Verify output

3. **Sign (if applicable)**
   - Code sign installer

4. **Create Release**
   - Tag in Git: `v1.0.0`
   - Upload to GitHub Releases
   - Add release notes

5. **Distribute**
   - Update download links
   - Notify users
   - Update documentation

6. **Monitor**
   - Watch for bug reports
   - Respond to user feedback
   - Plan next release

---

For more information, see:
- [README.md](README.md) - Project overview
- [INSTALLER_GUIDE.md](INSTALLER_GUIDE.md) - Detailed installer guide
- [QUICKSTART.md](QUICKSTART.md) - Quick start guide
